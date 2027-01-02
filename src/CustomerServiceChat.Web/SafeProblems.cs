using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace CustomerServiceChat.Web;

internal static class SafeProblems
{
    private const string MediaType = "application/problem+json";
    private static readonly string[] Fields =
        ["firstName", "lastName", "email", "password", "confirmation", "category", "orderReference", "text"];

    internal static string Trace(HttpContext context) =>
        Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

    internal static IActionResult Validation(ActionContext action)
    {
        // ModelState keys and messages can include submitted values and parser diagnostics.
        var errors = Fields.Where(name => action.ModelState[name]?.Errors.Count > 0)
            .ToDictionary(name => name, _ => new[] { "Check this field." });
        if (errors.Count == 0) errors["request"] = ["Check the request format."];
        var problem = Create(action.HttpContext, 400, "ValidationFailed");
        problem.Extensions["errors"] = errors;
        return new JsonResult(problem) { ContentType = MediaType, StatusCode = 400 };
    }

    internal static Task Write(HttpContext context, int status, string? code = null)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(Create(context, status, code),
            options: null, contentType: MediaType, cancellationToken: context.RequestAborted);
    }

    private static ProblemDetails Create(HttpContext context, int status, string? code)
    {
        code ??= status switch
        {
            400 => "InvalidRequest",
            401 => "AuthenticationRequired",
            403 => "Forbidden",
            404 => "NotFound",
            413 => "RequestTooLarge",
            429 => "RateLimited",
            500 => "UnexpectedFailure",
            503 => "ServiceUnavailable",
            _ => "RequestFailed"
        };
        return new ProblemDetails
        {
            Type = "urn:customer-service:problem:" + code,
            Title = ReasonPhrases.GetReasonPhrase(status),
            Status = status,
            Detail = code switch
            {
                "HttpsRequired" => "Use HTTPS.",
                "ValidationFailed" => "Check the indicated fields.",
                "RateLimited" => "Wait before trying again.",
                _ => "The request could not be completed."
            },
            Instance = "urn:uuid:" + context.TraceIdentifier,
            Extensions = { ["code"] = code, ["traceId"] = Trace(context),
                ["correlationId"] = context.TraceIdentifier }
        };
    }
}

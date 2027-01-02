using System.Text.Json.Serialization;
using CustomerServiceChat.Modules.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CustomerServiceChat.Web;

[ApiController]
[Route("api/v1/auth/register")]
public sealed class RegistrationController(ICustomerRegistration registration) : ControllerBase
{
    [JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
    public sealed class Form
    {
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? Email { get; init; }
        public string? Password { get; init; }
        public string? Confirmation { get; init; }
    }

    [HttpPost]
    public async Task<IActionResult> Register(Form form, CancellationToken cancellation)
    {
        if (!AccountPolicy.ValidName(form.FirstName)) ModelState.AddModelError("firstName", "Invalid");
        if (!AccountPolicy.ValidName(form.LastName)) ModelState.AddModelError("lastName", "Invalid");
        if (!AccountPolicy.ValidEmail(form.Email)) ModelState.AddModelError("email", "Invalid");
        if (!AccountPolicy.ValidPassword(form.Password)) ModelState.AddModelError("password", "Invalid");
        if (form.Confirmation == null || form.Password != form.Confirmation)
            ModelState.AddModelError("confirmation", "Invalid");
        if (!ModelState.IsValid) return SafeProblems.Validation(ControllerContext);

        await registration.RegisterAsync(form.FirstName!, form.LastName!, form.Email!, form.Password!, cancellation);
        return Accepted(new { message = "Registration request received. Please sign in." });
    }
}

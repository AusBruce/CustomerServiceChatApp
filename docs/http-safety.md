# Target HTTP boundary

[CS-027](https://github.com/AusBruce/CustomerServiceChatApp/issues/40) applies to CustomerServiceChat.Web only. The [API contract](architecture/api-contracts.md) governs future endpoints. No product endpoints or authentication flows are installed. Only the test assembly registers probes.

Serve HTTPS directly. Plaintext receives 400 without forwarding or a redirect. The host ignores forwarded scheme and peer headers. Same-origin requests work by default. Optional `HttpSafety:AllowedOrigins` entries must be canonical HTTPS origins without a trailing slash. Public cross-origin requests allow only the configured methods and Content-Type. Cross-origin cookies, bearer headers and upgrades are denied. No credentialed CORS is granted.

The following configurable transport limits are independent of product validation.

| Setting | Default | Effect |
| --- | --- | --- |
| HttpSafety:MaxBodyBytes | 65536 | Kestrel enforces streamed reads. Declared oversize requests receive 413 before dispatch. |
| HttpSafety:RequestsPerMinute | 120 | Fixed minute per route template and peer bucket, no queue. 429 includes Retry-After of 60 seconds. |

There are 1,024 buckets per route per process to bound memory. Peers may share a quota. Unmatched paths share a route. This limit applies after HTTPS, origin, declared length and preflight checks. Review these defaults before introducing proxies or endpoint-specific limits.

The server replaces inbound correlation values with a fresh GUID. Use X-Correlation-ID to match the problem instance and completion log. A W3C trace ID is separate. Logs use a route template, status, elapsed time and identifiers. Validation emits fixed messages under known fields or a request-level error. Unexpected failures after headers start abort the response.

Run `dotnet test tests/CustomerServiceChat.IntegrationTests -c Release --filter FullyQualifiedName~HttpSafetyTests` for the HTTP matrix, including an ephemeral HTTPS loopback transport. Revert the CS-027 changes together to return to the empty target host. Keep that host unexposed.

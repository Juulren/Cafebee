using Cafebee.Api.Localization;
using System.Security.Cryptography;
using System.Text;
using Cafebee.Api.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace Cafebee.Api.Filters;

/// <summary>
/// Marks an endpoint as staff-only. The request must send the admin key in the X-Admin-Key header.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AdminOnlyAttribute() : TypeFilterAttribute(typeof(AdminKeyFilter));

public class AdminKeyFilter(IOptions<AdminOptions> options) : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var expected = options.Value.ApiKey;
        var provided = context.HttpContext.Request.Headers[AdminOptions.HeaderName].ToString();

        if (string.IsNullOrEmpty(expected) || !KeysMatch(expected, provided))
        {
            context.Result = new ObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = Messages.Get("Unauthorized"),
                Detail = Messages.Get("This action is for staff only. Send a valid {0} header.", AdminOptions.HeaderName)
            })
            { StatusCode = StatusCodes.Status401Unauthorized };
        }
    }

    // Constant-time comparison so the key can't be guessed from response timing.
    private static bool KeysMatch(string expected, string provided) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(provided));
}

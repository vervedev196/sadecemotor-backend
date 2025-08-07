using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Hangfire.Dashboard;

namespace ClassifiedAds.BackgroundJobs;

public class HangfireDashboardAuthenticationFilter(HangfireDashboardAuthenticationFilterConfiguration configuration)
    : IDashboardAuthorizationFilter
{
    private const string AuthenticateHeaderKey = "WWW-Authenticate";
    private const string AuthenticateHeaderValue = @"Basic realm=""Hangfire Dashboard""";
    private const string AuthenticationFailedMessage = "Authentication is required.";

    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        var header = httpContext.Request.Headers["Authorization"];

        if (string.IsNullOrWhiteSpace(header))
        {
            UnAuthorizedResponse(httpContext);
            return false;
        }

        var authenticationHeader = AuthenticationHeaderValue.Parse(header);
        if (authenticationHeader.Scheme != "Basic")
        {
            UnAuthorizedResponse(httpContext);
            return false;
        }

        if (authenticationHeader.Parameter != null)
        {
            var credentialBytes = Convert.FromBase64String(authenticationHeader.Parameter);
            var parameters = Encoding.UTF8.GetString(credentialBytes).Split(':');
            var username = parameters[0];
            var password = parameters[1];

            var isAuthenticated = configuration.Users.Any(user => user.Username == username && user.Password == password);
            if (isAuthenticated)
            {
                return true;
            }
        }

        UnAuthorizedResponse(httpContext);
        return false;
    }

    private void UnAuthorizedResponse(HttpContext context, string message = null)
    {
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        context.Response.Headers.Append(AuthenticateHeaderKey, AuthenticateHeaderValue);
        context.Response.WriteAsync(message ?? AuthenticationFailedMessage);
    }
}

public class HangfireDashboardAuthenticationFilterConfiguration
{
    public IEnumerable<HangfireDashboardAuthenticationUser> Users { get; set; }
}

public class HangfireDashboardAuthenticationUser
{
    public required string Username { get; set; }
    public required string Password { get; set; }
}

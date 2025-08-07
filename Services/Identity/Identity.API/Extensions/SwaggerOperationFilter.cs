using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using SadeceMotor.Shared.Constants;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Identity.API.Extensions;

public class SwaggerOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var hasAuthorize = context.MethodInfo.DeclaringType != null &&
                           (context.MethodInfo.DeclaringType.GetCustomAttributes(true)
                                .OfType<AuthorizeAttribute>()
                                .Any() ||
                            context.MethodInfo.GetCustomAttributes(true)
                                .OfType<AuthorizeAttribute>()
                                .Any());

        if (!hasAuthorize)
        {
            return;
        }

        operation.Responses.Add("401", new OpenApiResponse { Description = "Unauthorized" });
        operation.Responses.Add("403", new OpenApiResponse { Description = "Forbidden" });
        operation.Security ??= new List<OpenApiSecurityRequirement>();

        var scheme = new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = ApiConfigurationConstants.DisplayName
            }
        };

        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [scheme] = new List<string>()
        });
    }
}
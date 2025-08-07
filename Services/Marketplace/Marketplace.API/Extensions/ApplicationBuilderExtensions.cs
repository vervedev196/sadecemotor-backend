using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Newtonsoft.Json;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Exceptions;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseDocumentation(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.DisplayRequestDuration();
            options.SwaggerEndpoint("v1/swagger.json", "API");
            options.RoutePrefix = "swagger";
            options.DefaultModelsExpandDepth(0);

        });

        return app;
    }

    public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(builder =>
        {
            builder.Run(async context =>
            {
                var response = new Response<object>();
                var responseStatusCode = StatusCodes.Status200OK;
                var errorFeature = context.Features.Get<IExceptionHandlerFeature>();
                var exception = errorFeature?.Error;

                switch (exception)
                {
                    case ValidationException validationException:
                        response.Errors = validationException.Errors.Select(err => err.ErrorMessage).ToList();
                        responseStatusCode = StatusCodes.Status406NotAcceptable;
                        break;
                    case BaseException baseException:
                        response.Errors = new List<string> { baseException.Message };
                        responseStatusCode = baseException.StatusCode;
                        break;
                    default:
                        {
                            response.Errors = new List<string> { "Unhandled Exception" };
                            responseStatusCode = StatusCodes.Status500InternalServerError;
                            break;
                        }
                }

                context.Response.StatusCode = responseStatusCode;
                context.Response.ContentType = "application/json";

                var responseText = JsonConvert.SerializeObject(response, JsonConstants.SerializerSettings);
                await context.Response.WriteAsync(responseText, Encoding.UTF8);
            });
        });

        return app;
    }
}
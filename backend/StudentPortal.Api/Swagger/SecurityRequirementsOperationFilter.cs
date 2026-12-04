using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace StudentPortal.Api.Swagger;

/// <summary>
/// Documentation only - it does not change how authorization works.
/// Shows the padlock (JWT) on endpoints that carry [Authorize], hides it on [AllowAnonymous] ones,
/// and documents the 401 / 403 answers that the existing JWT + role checks already produce.
/// </summary>
public class SecurityRequirementsOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;

        var authorize = metadata.OfType<AuthorizeAttribute>().ToList();
        var allowAnonymous = metadata.OfType<AllowAnonymousAttribute>().Any();

        if (allowAnonymous || authorize.Count == 0) return;

        operation.Security = new List<OpenApiSecurityRequirement>
        {
            new()
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                }] = new List<string>()
            }
        };

        operation.Responses.TryAdd("401", new OpenApiResponse
        {
            Description = "Unauthorized - the JWT is missing, invalid or expired."
        });

        if (authorize.Any(a => !string.IsNullOrWhiteSpace(a.Roles)))
        {
            operation.Responses.TryAdd("403", new OpenApiResponse
            {
                Description = "Forbidden - the logged-in user is not in the required role (Teacher)."
            });
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ChapterApi.Swagger;

/// <summary>
/// Aplica o requisito Bearer apenas aos endpoints marcados com [Authorize].
/// Endpoints marcados com [AllowAnonymous] permanecem públicos no Swagger.
/// </summary>
public sealed class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var method = context.MethodInfo;
        var controller = method.DeclaringType;

        var allowsAnonymous = method.GetCustomAttributes(inherit: true).OfType<IAllowAnonymous>().Any()
            || controller?.GetCustomAttributes(inherit: true).OfType<IAllowAnonymous>().Any() == true;

        if (allowsAnonymous)
        {
            return;
        }

        var requiresAuthorization = method.GetCustomAttributes(inherit: true).OfType<IAuthorizeData>().Any()
            || controller?.GetCustomAttributes(inherit: true).OfType<IAuthorizeData>().Any() == true;

        if (!requiresAuthorization)
        {
            return;
        }

        operation.Security ??= new List<OpenApiSecurityRequirement>();
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            }] = Array.Empty<string>()
        });
    }
}

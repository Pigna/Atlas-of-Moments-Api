using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;

namespace AtlasOfMoments.Api.ApplicationExtensions.Auth0;

[ExcludeFromCodeCoverage]
internal sealed class CustomOpenApiTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        var jwtBearerOptions = context.ApplicationServices.GetService<IOptions<JwtBearerOptions>>()?.Value;

        if (jwtBearerOptions?.Audience is null || jwtBearerOptions.Authority is null)
        {
            // If Authority or Audience is not configured, skip adding security definitions
            return Task.CompletedTask;
        }

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            [JwtBearerDefaults.AuthenticationScheme] = CreateOpenApiSecurityScheme(jwtBearerOptions.Authority, jwtBearerOptions.Audience)
        };

        // var bearerSecurityRequirement = new OpenApiSecurityRequirement
        // {
        //     [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = []
        // };
        // document.Security ??= [];
        // document.Security.Add(bearerSecurityRequirement);

        return Task.CompletedTask;
    }

    private static OpenApiSecurityScheme CreateOpenApiSecurityScheme(string authority, string audience)
        => new()
        {
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.OAuth2,
            Flows = new OpenApiOAuthFlows
            {
                Implicit = new OpenApiOAuthFlow
                {
                    AuthorizationUrl = new Uri($"{authority}authorize?audience={audience}"),
                    Scopes = new Dictionary<string, string>
                    {
                        {audience, audience}
                    }
                }
            },
            Description = "OAuth2 implicit flow for Auth0 authentication. Use this for interactive login through Scalar UI."
        };
}

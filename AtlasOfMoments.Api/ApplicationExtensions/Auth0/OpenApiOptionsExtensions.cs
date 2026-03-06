using System;
using Microsoft.AspNetCore.OpenApi;

namespace AtlasOfMoments.Api.ApplicationExtensions.Auth0;

/// <summary>
/// Extension methods for configuring OpenAPI options.
/// </summary>
internal static class OpenApiOptionsExtensions
{
    /// <summary>
    /// Adds a custom OpenAPI document transformer for Auth0 authentication.
    /// </summary>
    /// <param name="options">The OpenAPI options to configure.</param>
    /// <returns>The configured OpenAPI options.</returns>
    public static OpenApiOptions AddCustomOpenApiTransformer(this OpenApiOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        options.AddDocumentTransformer<CustomOpenApiTransformer>();
        return options;
    }
}

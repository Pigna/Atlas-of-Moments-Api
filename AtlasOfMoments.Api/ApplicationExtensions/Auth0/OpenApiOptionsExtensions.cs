using System;
using Microsoft.AspNetCore.OpenApi;

namespace AtlasOfMoments.Api.ApplicationExtensions.Auth0;

public static class OpenApiOptionsExtensions
{
    public static OpenApiOptions AddCustomOpenApiTransformer(this OpenApiOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        options.AddDocumentTransformer<CustomOpenApiTransformer>();
        return options;
    }
}

using System;
using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AtlasOfMoments.Api.ApplicationExtensions.Auth0;

[ExcludeFromCodeCoverage]
internal sealed class JwtBearerOptionsConfiguration : IPostConfigureOptions<JwtBearerOptions>
{
    private readonly Auth0ApplicationOptions _options;

    public JwtBearerOptionsConfiguration(IOptions<Auth0ApplicationOptions> options)
    {
        _options = options.Value;
    }

    public void PostConfigure(string? name, JwtBearerOptions options)
    {
        options.Authority = _options.Authority;
        options.Audience = _options.Audience;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            NameClaimType = ClaimTypes.NameIdentifier,
            ClockSkew = TimeSpan.FromMinutes(5),
            RequireSignedTokens = true,
            RequireExpirationTime = true,
            ValidateLifetime = true,
            ValidateAudience = true,
            ValidAudience = _options.Audience,
            ValidateIssuer = true,
            ValidIssuer = _options.Authority
        };
    }
}

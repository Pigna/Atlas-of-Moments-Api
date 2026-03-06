using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

namespace AtlasOfMoments.Api.ApplicationExtensions.Auth0;

[ExcludeFromCodeCoverage]
internal sealed class ScalarAuth0Configuration : IConfigureOptions<ScalarOptions>
{
    private readonly IOptionsMonitor<Auth0ApplicationOptions> _options;
    private readonly string[] _additionalScopes;

    public ScalarAuth0Configuration(IOptionsMonitor<Auth0ApplicationOptions> options, string []? additionalScopes = null)
    {
        _options = options;
        _additionalScopes = additionalScopes ?? [];
    }

    public void Configure(ScalarOptions options)
    {
        var selectedScopes = new List<string>
        {
            _options.CurrentValue.Audience
        };
        selectedScopes.AddRange(_additionalScopes);

        var implicitFlow = new ImplicitFlow()
        {
            ClientId = _options.CurrentValue.ClientId,
            SelectedScopes = selectedScopes.ToArray()
        };

        if (!string.IsNullOrEmpty(_options.CurrentValue.Domain))
        {
            implicitFlow.AdditionalQueryParameters = new Dictionary<string, string>
            {
                ["connection"] = _options.CurrentValue.Connection
            };
        }

        options.Authentication = new ScalarAuthenticationOptions()
        {
            SecuritySchemes = new Dictionary<string, ScalarSecurityScheme>()
            {
                [JwtBearerDefaults.AuthenticationScheme] = new ScalarOAuth2SecurityScheme()
                {
                    Flows = new ScalarFlows()
                    {
                        Implicit = implicitFlow
                    }
                }
            },
            PreferredSecuritySchemes = [JwtBearerDefaults.AuthenticationScheme]
        };
    }
}

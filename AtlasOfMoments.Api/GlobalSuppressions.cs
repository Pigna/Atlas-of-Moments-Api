using System.Diagnostics.CodeAnalysis;

[assembly: SuppressMessage("Design", "CA1515:Consider making public types internal", Justification = "Controllers must be public for ASP.NET Core discovery and OpenAPI/Scalar documentation", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Api.Controllers")]
[assembly: SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Internal classes are instantiated via dependency injection", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Api.ApplicationExtensions.Auth0")]

namespace AtlasOfMoments.Api.ApplicationExtensions.Auth0;

/// <summary>
/// Configuration options for Auth0 authentication.
/// </summary>
internal sealed class Auth0ApplicationOptions
{
    /// <summary>
    /// Gets or sets the Auth0 domain.
    /// </summary>
    public string Domain { get; set; } = null!;

    /// <summary>
    /// Gets the Auth0 authority URL.
    /// </summary>
    public string Authority => $"https://{Domain}/";

    /// <summary>
    /// Gets the Auth0 issuer URL.
    /// </summary>
    public string Issuer => $"https://{Domain}/";

    /// <summary>
    /// Gets or sets the Auth0 API audience identifier.
    /// </summary>
    public string Audience { get; set; } = null!;

    /// <summary>
    /// Gets or sets the optional description for the audience.
    /// </summary>
    public string? AudienceDescription { get; set; }

    /// <summary>
    /// Gets or sets the Auth0 client ID for the application.
    /// </summary>
    public string ClientId { get; set; } = null!;

    /// <summary>
    /// Gets or sets the Auth0 connection name.
    /// </summary>
    public string Connection { get; set; } = null!;
}

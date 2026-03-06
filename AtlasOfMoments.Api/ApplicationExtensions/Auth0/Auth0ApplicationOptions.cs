namespace AtlasOfMoments.Api.ApplicationExtensions.Auth0;

public class Auth0ApplicationOptions
{
    public string Domain { get; set; } = null!;

    public string Authority => $"https://{Domain}/";

    public string Issuer => $"https://{Domain}/";

    public string Audience { get; set; } = null!;

    public string? AudienceDescription { get; set; }

    public string ClientId { get; set; } = null!;

    public string Connection { get; set; } = null!;
}

namespace Cafebee.Api.Options;

/// <summary>
/// Staff access. The key is sent in the X-Admin-Key header.
/// Override it with the environment variable Admin__ApiKey in production.
/// </summary>
public class AdminOptions
{
    public const string SectionName = "Admin";
    public const string HeaderName = "X-Admin-Key";

    public string ApiKey { get; set; } = string.Empty;
}

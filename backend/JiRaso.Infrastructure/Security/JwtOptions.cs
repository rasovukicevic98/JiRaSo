namespace JiRaso.Infrastructure.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "JiRaso";
    public string Audience { get; set; } = "JiRaso";
    public string Key { get; set; } = null!;
    public int ExpiryMinutes { get; set; } = 480;
}

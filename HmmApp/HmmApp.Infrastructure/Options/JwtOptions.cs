namespace HmmApp.Infrastructure.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "HmmApp";

    public string Audience { get; set; } = "HmmAppClient";

    public int ExpirationMinutes { get; set; } = 1440;
}

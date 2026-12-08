using System;

namespace BookingSystem.Application.Options;

public class JwtOptions
{
    public string Secret { get; set; } = null!;
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public int ExpirationInSeconds { get; set; } = 86400;
}

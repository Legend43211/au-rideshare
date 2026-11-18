using System.Security.Cryptography;
using System.Text;

namespace AuRideShare.Api.Services;

public record EmailConfirmationToken(string Token, string Hash, DateTime Expires);

public static class EmailConfirmationService
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(24);

    public static EmailConfirmationToken CreateToken()
    {
        var tokenBytes = RandomNumberGenerator.GetBytes(32);
        var token = Convert.ToHexString(tokenBytes);

        return new EmailConfirmationToken(
            token,
            HashToken(token),
            DateTime.UtcNow.Add(TokenLifetime));
    }

    public static string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
}

using System.Security.Cryptography;
using System.Text;

namespace Maza.Infrastructure.Payments;

/// <summary>
/// Shared HMAC-SHA256 signing/verification helper for payment-gateway webhooks. Both Alif Mobi and
/// Korti Milli adapters use the same primitive (sign the raw request body with a shared secret,
/// hex-encode the digest) — the exact convention (hex vs base64, which header) is an ASSUMPTION; see
/// the options classes for notes on what to confirm with real provider docs.
/// </summary>
public static class HmacSignatureHelper
{
    public static string ComputeHexSignature(string secret, string payload)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static bool VerifyHexSignature(string secret, string payload, string? signature)
    {
        if (string.IsNullOrWhiteSpace(signature))
        {
            return false;
        }

        var expected = ComputeHexSignature(secret, payload);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected.ToLowerInvariant()),
            Encoding.UTF8.GetBytes(signature.Trim().ToLowerInvariant()));
    }
}

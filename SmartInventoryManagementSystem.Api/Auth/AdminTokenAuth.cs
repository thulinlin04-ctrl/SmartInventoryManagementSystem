using System;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartInventoryManagementSystem.Model.Admin;

namespace SmartInventoryManagementSystem.Api.Auth;

public sealed class AdminTokenService
{
    public const string SchemeName = "AdminBearer";
    private readonly byte[] _key;
    private readonly TimeSpan _lifetime;

    public AdminTokenService(string signingKey, int lifetimeHours = 12)
    {
        if (string.IsNullOrWhiteSpace(signingKey) || signingKey.Length < 16)
            throw new InvalidOperationException("Auth:SigningKey must be at least 16 characters.");
        _key = Encoding.UTF8.GetBytes(signingKey);
        _lifetime = TimeSpan.FromHours(lifetimeHours <= 0 ? 12 : lifetimeHours);
    }

    private sealed record Payload(int Uid, int Bid, string Role, string Name, string Email, long Exp);

    public string Issue(AuthUserInfo user)
    {
        var payload = new Payload(user.UserId, user.BusinessId, user.Role, user.FullName, user.Email,
            DateTimeOffset.UtcNow.Add(_lifetime).ToUnixTimeSeconds());
        var payloadB64 = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(payload));
        var sigB64 = Base64UrlEncode(Sign(payloadB64));
        return $"{payloadB64}.{sigB64}";
    }

    public ClaimsPrincipal? Validate(string token)
    {
        var parts = token.Split('.');
        if (parts.Length != 2) return null;

        byte[] providedSig;
        try { providedSig = Base64UrlDecode(parts[1]); }
        catch { return null; }

        var expectedSig = Sign(parts[0]);
        if (!CryptographicOperations.FixedTimeEquals(providedSig, expectedSig)) return null;

        Payload? payload;
        try { payload = JsonSerializer.Deserialize<Payload>(Base64UrlDecode(parts[0])); }
        catch { return null; }

        if (payload is null || payload.Exp < DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            return null;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, payload.Uid.ToString()),
            new Claim("business_id", payload.Bid.ToString()),
            new Claim(ClaimTypes.Role, payload.Role),
            new Claim(ClaimTypes.Name, payload.Name),
            new Claim(ClaimTypes.Email, payload.Email)
        };
        return new ClaimsPrincipal(new ClaimsIdentity(claims, SchemeName));
    }

    private byte[] Sign(string data)
    {
        using var hmac = new HMACSHA256(_key);
        return hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Base64UrlDecode(string input)
    {
        var padded = input.Replace('-', '+').Replace('_', '/');
        padded = (padded.Length % 4) switch
        {
            2 => padded + "==",
            3 => padded + "=",
            _ => padded
        };
        return Convert.FromBase64String(padded);
    }
}

public sealed class AdminTokenAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    AdminTokenService tokens)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(header) || !header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.NoResult());

        var token = header["Bearer ".Length..].Trim();
        var principal = tokens.Validate(token);
        if (principal is null)
            return Task.FromResult(AuthenticateResult.Fail("Invalid or expired token."));

        var ticket = new AuthenticationTicket(principal, AdminTokenService.SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

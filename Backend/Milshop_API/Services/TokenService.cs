using System.Collections.Concurrent;
using Milshop.Core.Services.Interface;

namespace Milshop.Api.Services;

public class TokenService : ITokenService
{
    private static readonly ConcurrentDictionary<string, TokenEntry> _store = new();
    private static readonly Random _random = new();
    private static readonly TimeSpan Expiration = TimeSpan.FromMinutes(15);

    public string GenerateToken(string email)
    {
        var token = _random.Next(0, 1_000_000).ToString("D6");
        _store[email] = new TokenEntry(token, DateTime.UtcNow + Expiration);
        return token;
    }

    public bool ValidateToken(string email, string token)
    {
        if (!_store.TryGetValue(email, out var entry))
            return false;

        if (DateTime.UtcNow > entry.ExpiresAt)
        {
            _store.TryRemove(email, out _);
            return false;
        }

        if (entry.Token != token)
            return false;

        _store.TryRemove(email, out _);
        return true;
    }

    private record TokenEntry(string Token, DateTime ExpiresAt);
}

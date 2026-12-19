using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Domain.Sessions;

public sealed class RefreshToken
{
    private RefreshToken() { }
    internal RefreshToken(
        string tokenHash,
        DateTimeOffset issuedAt,
        DateTimeOffset expiresAt)
    {
        ValidateHash(tokenHash, nameof(tokenHash));

        if (expiresAt <= issuedAt)
            throw new ArgumentOutOfRangeException(nameof(expiresAt));

        Id = Guid.NewGuid();
        TokenHash = tokenHash;
        IssuedAt = issuedAt.ToUniversalTime();
        ExpiresAt = expiresAt.ToUniversalTime();
    }
    public Guid Id { get; private set; }
    public string TokenHash { get; private set; } = null!;
    public DateTimeOffset IssuedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? ConsumedAt { get; private set; }

    internal bool MatchesHash(string tokenHash) 
    {
        return string.Equals(
            TokenHash,
            tokenHash,
            StringComparison.Ordinal);
    }

    internal void Consume(DateTimeOffset now)
    {
        if (ConsumedAt is not null)
            throw new InvalidOperationException(
                "Refresh toke has already been consume.");

        if (now < IssuedAt || now >= ExpiresAt)
            throw new InvalidOperationException(
                "Refresh token is outside its validity window.");

        ConsumedAt = now.ToUniversalTime();
    }

    internal static void ValidateHash(
        string? tokenHash,
        string parameterName) 
    {
        if (tokenHash is null || tokenHash.Length != 64)
            throw new ArgumentException(
                "A lowercase SHA-256 hexadecimal hash is requeid.",
                parameterName);

        foreach (var character in tokenHash)
        {
            var isDigit = character is >= '0' and <= '9';
            var isLowerHex = character is >= 'a' and <= 'f';

            if (!isDigit && !isLowerHex)
                throw new ArgumentException(
                    "A lowercase SHA-256 hexadecimal hash is required.",
                    parameterName);
        }

    }
}

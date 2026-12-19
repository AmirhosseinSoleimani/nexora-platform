using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Domain.Sessions;

public sealed class AuthenticationSession
{
    private readonly List<RefreshToken> _refreshTokens = [];
    public AuthenticationSession(
        Guid userAccountId,
        DateTimeOffset now,
        TimeSpan lifetime)
    {
        if (userAccountId == Guid.Empty)
            throw new ArgumentException(
                "User account ID is required.",
                nameof(userAccountId));

        if (lifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(lifetime));

        Id = Guid.NewGuid();
        UserAccountId = userAccountId;
        CreatedAt = now.ToUniversalTime();
        ExpiresAt = CreatedAt.Add(lifetime);
    }
    public Guid Id { get; private set; }
    public Guid UserAccountId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    public bool IsActiveAt(DateTimeOffset now)
    {
        return RevokedAt is null
            && now >= CreatedAt
            && now < ExpiresAt;
    }

    public bool Revoke(DateTimeOffset now)
    {
        if (now < CreatedAt)
            throw new InvalidOperationException(
                "Session cannot be revoked before creation.");

        if (!IsActiveAt(now))
            return false;

        RevokedAt = now.ToUniversalTime();
        return true;
    }

    public Guid IssueInitialRefreshToken(
        string tokenHash,
        DateTimeOffset now,
        TimeSpan lifetime)
    {
        ValidateLifetime(lifetime);

        if (!IsActiveAt(now))
            throw new InvalidOperationException(
                "Session must be active.");

        if (_refreshTokens.Count != 0)
            throw new InvalidOperationException(
                "Initial refresh token has already been issued.");

        var token = new RefreshToken(
            tokenHash,
            now,
            CalculateTokenExpiration(now, lifetime));

        _refreshTokens.Add(token);

        return token.Id;
    }

    public RefreshTokenRotationResult RotateRefreshToken(
        string presentedTokenHash,
        string nextTokenHash,
        DateTimeOffset now,
        TimeSpan lifetime)
    {
        RefreshToken.ValidateHash(presentedTokenHash, nameof(presentedTokenHash));

        RefreshToken.ValidateHash(nextTokenHash, nameof(nextTokenHash));

        ValidateLifetime(lifetime);

        if (!IsActiveAt(now))
            return RefreshTokenRotationResult.SessionInactive;

        var token = _refreshTokens.FirstOrDefault(
            x => x.MatchesHash(presentedTokenHash));

        if (token is null)
            return RefreshTokenRotationResult.InvalidToken;

        if (token.ConsumedAt is not null)
        {
            Revoke(now);

            return RefreshTokenRotationResult.ReplayDetected;
        }

        if (now < token.IssuedAt)
            return RefreshTokenRotationResult.InvalidToken;

        if (now >= token.ExpiresAt)
            return RefreshTokenRotationResult.ExpiredToken;

        if (_refreshTokens.Any(
            x => x.MatchesHash(nextTokenHash)))
        {
            throw new InvalidOperationException(
                "Refresh token has must be unique.");
        }

        var nextToken = new RefreshToken(
            nextTokenHash,
            now,
            CalculateTokenExpiration(now, lifetime));

        token.Consume(now);

        _refreshTokens.Add(nextToken);

        return RefreshTokenRotationResult.Rotated;
    }

    private DateTimeOffset CalculateTokenExpiration(
        DateTimeOffset now,
        TimeSpan lifetime)
    {
        var resquestedExpiration = now.ToUniversalTime().Add(lifetime);
        return resquestedExpiration < ExpiresAt 
            ? resquestedExpiration 
            : ExpiresAt;
    }

    private static void ValidateLifetime(TimeSpan timeSpan)
    {
        if (timeSpan <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(timeSpan));
    }
}

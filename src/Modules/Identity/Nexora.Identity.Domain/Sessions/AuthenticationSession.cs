using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Domain.Sessions;

public sealed class AuthenticationSession
{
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
            throw new ArgumentException(
                "Expiration must be after creation.",
                nameof(lifetime));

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
}

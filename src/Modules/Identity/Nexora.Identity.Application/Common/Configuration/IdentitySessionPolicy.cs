using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Common.Configuration;

public sealed record IdentitySessionPolicy
{
    public TimeSpan SessionLifetime { get; }

    public TimeSpan RefreshTokenLifetime { get; }

    public IdentitySessionPolicy(
        TimeSpan sessionLifetime,
        TimeSpan refreshTokenLifetime)
    {
        if (sessionLifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(sessionLifetime));

        if (refreshTokenLifetime <= TimeSpan.Zero ||
            refreshTokenLifetime > sessionLifetime)
            throw new ArgumentOutOfRangeException(
                nameof(refreshTokenLifetime));

        SessionLifetime = sessionLifetime;
        RefreshTokenLifetime = refreshTokenLifetime;
    }
}

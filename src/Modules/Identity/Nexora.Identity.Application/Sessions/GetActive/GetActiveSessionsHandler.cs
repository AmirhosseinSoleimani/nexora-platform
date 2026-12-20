using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Application.Sessions.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.GetActive;

public sealed class GetActiveSessionsHandler(
    IAuthenticatedSessionContext actor,
    IAuthenticationSessionRepository sessions,
    TimeProvider clock)
{
    public async Task<IReadOnlyList<ActiveSessionDto>> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        if (actor.UserAccountId == Guid.Empty ||
            actor.SessionId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Authenticated session is required.");
        }

        var now = clock.GetUtcNow();

        var activeSessions =
            await sessions.GetActiveByAccountIdAsync(
                actor.UserAccountId,
                now,
                cancellationToken);

        return activeSessions
            .Where(s =>
                s.UserAccountId == actor.UserAccountId &&
                s.IsActiveAt(now))
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new ActiveSessionDto(
                s.Id,
                s.CreatedAt,
                s.ExpiresAt,
                s.Id == actor.SessionId))
            .ToArray();
    }
}

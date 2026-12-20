using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Application.Sessions.Contracts;

namespace Nexora.Identity.Application.Sessions.LogoutAll;

public sealed class LogoutAllSessionsHandler(
    IAuthenticatedSessionContext actor,
    IAuthenticationSessionRepository sessions,
    IIdentityUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<int> HandleAsync(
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

        var count = 0;

        foreach (var session in activeSessions)
        {
            if (session.UserAccountId == actor.UserAccountId &&
                session.Revoke(now))
            {
                count++;
            }
        }

        if (count > 0)
        {
            await unitOfWork.SaveChangesAsync(
                cancellationToken);
        }

        return count;
    }
}
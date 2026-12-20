using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Application.Sessions.Contracts;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Lifecycle;

public sealed class DisableOwnAccountHandler(
    IAuthenticatedSessionContext actor,
    IUserAccountRepository accounts,
    IAuthenticationSessionRepository sessions,
    IIdentityUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<bool> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        if (actor.UserAccountId == Guid.Empty ||
            actor.SessionId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Authenticated session is required.");
        }

        var account = await accounts.GetByIdAsync(
            actor.UserAccountId,
            cancellationToken);

        if (account is null ||
            account.Status != AccountStatus.Active)
        {
            return false;
        }

        var now = clock.GetUtcNow();

        account.Disable();

        var activeSessions =
            await sessions.GetActiveByAccountIdAsync(
                account.Id,
                now,
                cancellationToken);

        foreach (var session in activeSessions)
        {
            if (session.UserAccountId == account.Id)
                session.Revoke(now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
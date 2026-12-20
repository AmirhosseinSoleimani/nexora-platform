using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Application.Sessions.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Revoke;

public sealed class RevokeSessionHandler(
    IAuthenticatedSessionContext actor,
    IAuthenticationSessionRepository sessions,
    IIdentityUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<RevokeSessionOutcome> HandleAsync(
        RevokeSessionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (actor.UserAccountId == Guid.Empty ||
            actor.SessionId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Authenticated session is required.");
        }

        if (command.SessionId == Guid.Empty)
            return RevokeSessionOutcome.NotFound;

        var session = await sessions.GetByIdAsync(
            command.SessionId,
            cancellationToken);

        if (session is null ||
            session.UserAccountId != actor.UserAccountId)
        {
            return RevokeSessionOutcome.NotFound;
        }

        if (!session.Revoke(clock.GetUtcNow()))
            return RevokeSessionOutcome.AlreadyInactive;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return RevokeSessionOutcome.Revoked;
    }
}

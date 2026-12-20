using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Lifecycle;

public sealed class ReactivateAccountHandler(
    IAuthenticatedSessionContext actor,
    IAccountAdministrationAuthorizer authorizer,
    IUserAccountRepository accounts,
    IIdentityUnitOfWork unitOfWork)
{
    public async Task<bool> HandleAsync(
        ReactivateAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (actor.UserAccountId == Guid.Empty ||
            actor.SessionId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Authenticated session is required.");
        }

        if (command.TargetUserAccountId == Guid.Empty)
            return false;

        var authorized = await authorizer.CanReactivateAsync(
            actor.UserAccountId,
            command.TargetUserAccountId,
            cancellationToken);

        if (!authorized)
            return false;

        var account = await accounts.GetByIdAsync(
            command.TargetUserAccountId,
            cancellationToken);

        if (account is null ||
            account.Status != AccountStatus.Disabled ||
            account.EmailVerifiedAt is null)
        {
            return false;
        }

        account.Reactivate();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
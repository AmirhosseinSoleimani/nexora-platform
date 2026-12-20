using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.EmailChanges.Cancel;

public sealed class CancelEmailChangeHandler(
    IAuthenticatedSessionContext actor,
    IUserAccountRepository accounts,
    IIdentityUnitOfWork unitOfWork)
{
    public async Task<bool> HandleAsync(
        CancelEmailChangeCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (actor.UserAccountId == Guid.Empty ||
            actor.SessionId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Authenticated session is required.");
        }

        var account = await accounts.GetByIdAsync(
            actor.UserAccountId,
            cancellationToken);

        var request = account?.CurrentEmailChangeRequest;

        if (account is null ||
            request is null ||
            request.Id != command.RequestId ||
            request.Status != EmailChangeStatus.Pending)
        {
            return false;
        }

        account.CancelEmailChange(request.Id);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
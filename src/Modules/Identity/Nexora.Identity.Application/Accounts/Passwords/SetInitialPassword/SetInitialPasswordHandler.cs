using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Accounts.Passwords.Contracts;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Passwords.SetInitialPassword;

public sealed class SetInitialPasswordHandler(
    IAuthenticatedSessionContext actor,
    IUserAccountRepository accounts,
    IPasswordPolicy passwordPolicy,
    IPasswordHasher passwordHasher,
    IIdentityUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<bool> HandleAsync(
        SetInitialPasswordCommand command,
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

        if (account is null ||
            account.Status != AccountStatus.Active ||
            account.HasPassword)
        {
            return false;
        }

        if (!await passwordPolicy.IsAcceptableAsync(
                command.NewPassword,
                cancellationToken))
        {
            return false;
        }

        account.SetInitialPassword(
            passwordHasher.Hash(command.NewPassword),
            clock.GetUtcNow());

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

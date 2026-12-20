using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Accounts.Passwords.Contracts;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Application.Sessions.Contracts;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Passwords.ChangePassword;

public sealed class ChangePasswordHandler(
    IAuthenticatedSessionContext actor,
    IUserAccountRepository accounts,
    IPasswordHasher passwordHasher,
    IPasswordPolicy passwordPolicy,
    IAuthenticationSessionRepository sessions,
    IIdentityUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<bool> HandleAsync(
        ChangePasswordCommand command,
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
            !account.HasPassword)
        {
            return false;
        }

        var encoded = account.PasswordCredential!.EncodedHash;

        if (passwordHasher.Verify(
                encoded,
                command.CurrentPassword) == PasswordCheckResult.Invalid)
        {
            return false;
        }

        if (passwordHasher.Verify(
                encoded,
                command.NewPassword) != PasswordCheckResult.Invalid)
        {
            return false;
        }

        if (!await passwordPolicy.IsAcceptableAsync(
                command.NewPassword,
                cancellationToken))
        {
            return false;
        }

        var now = clock.GetUtcNow();

        account.ChangePassword(
            passwordHasher.Hash(command.NewPassword),
            now);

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

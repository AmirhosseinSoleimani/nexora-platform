using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Accounts.Passwords.Contracts;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Application.Sessions.Contracts;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.PasswordRecovery.Confirm;

public sealed class ConfirmPasswordResetHandler(
    IUserAccountRepository accounts,
    IPasswordPolicy passwordPolicy,
    IPasswordHasher passwordHasher,
    IEmailChallengeService challenges,
    IAuthenticationSessionRepository sessions,
    IIdentityUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<bool> HandleAsync(
        ConfirmPasswordResetCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var account = await accounts.FindByEmailAsync(
            command.Email,
            cancellationToken);

        if (account is null ||
            account.Status != AccountStatus.Active)
        {
            return false;
        }

        if (!await passwordPolicy.IsAcceptableAsync(
                command.NewPassword,
                cancellationToken))
        {
            return false;
        }

        if (account.HasPassword &&
            passwordHasher.Verify(
                account.PasswordCredential!.EncodedHash,
                command.NewPassword) != PasswordCheckResult.Invalid)
        {
            return false;
        }

        var now = clock.GetUtcNow();

        var verified = await challenges.VerifyAndConsumeAsync(
            account.Id,
            account.Email,
            EmailChallengePurpose.PasswordReset,
            null,
            command.Code,
            now,
            cancellationToken);

        if (!verified)
            return false;

        var newHash = passwordHasher.Hash(command.NewPassword);

        if (account.HasPassword)
            account.ChangePassword(newHash, now);
        else
            account.SetInitialPassword(newHash, now);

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

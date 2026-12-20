using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.EmailChanges.Confirm;

public sealed class ConfirmEmailChangeHandler(
    IAuthenticatedSessionContext actor,
    IUserAccountRepository accounts,
    IEmailChallengeService challenges,
    IIdentityUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<bool> HandleAsync(
        ConfirmEmailChangeCommand command,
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
        var now = clock.GetUtcNow();

        if (account is null ||
            account.Status != AccountStatus.Active ||
            request is null ||
            request.Id != command.RequestId ||
            request.Status != EmailChangeStatus.Pending ||
            now < request.RequestedAt ||
            now >= request.ExpiresAt)
        {
            return false;
        }

        var existing = await accounts.FindByEmailAsync(
            request.NewEmail,
            cancellationToken);

        if (existing is not null &&
            existing.Id != account.Id)
        {
            return false;
        }

        var verified = await challenges.VerifyAndConsumeAsync(
            account.Id,
            request.NewEmail,
            EmailChallengePurpose.EmailChange,
            request.Id,
            command.Code,
            now,
            cancellationToken);

        if (!verified)
            return false;

        account.ApplyVerifiedEmailChange(
            request.Id,
            now);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

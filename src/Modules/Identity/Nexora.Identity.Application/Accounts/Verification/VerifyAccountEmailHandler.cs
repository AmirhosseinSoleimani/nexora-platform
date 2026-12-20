using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Verification;

public sealed class VerifyAccountEmailHandler(
    IUserAccountRepository accounts,
    IEmailChallengeService challenges,
    IIdentityUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<bool> HandleAsync(
        VerifyAccountEmailCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var account = await accounts.FindByEmailAsync(
            command.Email,
            cancellationToken);

        if (account is null ||
            account.Status != AccountStatus.PendingVerification)
        {
            return false;
        }

        var verified = await challenges.VerifyAndConsumeAsync(
            account.Id,
            account.Email,
            EmailChallengePurpose.AccountVerification,
            null,
            command.Code,
            clock.GetUtcNow(),
            cancellationToken);

        if (!verified)
            return false;

        account.MarkEmailAsVerified();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

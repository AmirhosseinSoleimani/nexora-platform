using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Configuration;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.PasswordRecovery.Request;

public sealed class RequestPasswordResetHandler(
    IUserAccountRepository accounts,
    IEmailChallengeService challenges,
    IIdentityUnitOfWork unitOfWork,
    IdentityEmailPolicy policy,
    TimeProvider clock)
{
    public async Task HandleAsync(
        RequestPasswordResetCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var email = command.Email?.Trim();

        if (string.IsNullOrWhiteSpace(email))
            return;

        var account = await accounts.FindByEmailAsync(
            email,
            cancellationToken);

        if (account is null ||
            account.Status != AccountStatus.Active)
        {
            return;
        }

        await challenges.IssueAsync(
            account.Id,
            account.Email,
            EmailChallengePurpose.PasswordReset,
            null,
            clock.GetUtcNow().Add(policy.PasswordResetLifetime),
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

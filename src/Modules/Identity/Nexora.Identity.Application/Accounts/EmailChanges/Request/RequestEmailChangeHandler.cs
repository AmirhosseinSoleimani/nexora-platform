using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Configuration;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace Nexora.Identity.Application.Accounts.EmailChanges.Request;

public sealed class RequestEmailChangeHandler(
    IAuthenticatedSessionContext actor,
    IUserAccountRepository accounts,
    IEmailChallengeService challenges,
    IIdentityUnitOfWork unitOfWork,
    IdentityEmailPolicy policy,
    TimeProvider clock)
{
    public async Task<RequestEmailChangeResult> HandleAsync(
        RequestEmailChangeCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (actor.UserAccountId == Guid.Empty ||
            actor.SessionId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Authenticated session is required.");
        }

        var email = command.NewEmail?.Trim();

        if (string.IsNullOrWhiteSpace(email) ||
            !MailAddress.TryCreate(email, out var parsed) ||
            !string.Equals(
                parsed.Address,
                email,
                StringComparison.OrdinalIgnoreCase))
        {
            return new RequestEmailChangeResult.Rejected();
        }

        var account = await accounts.GetByIdAsync(
            actor.UserAccountId,
            cancellationToken);

        if (account is null ||
            account.Status != AccountStatus.Active ||
            string.Equals(
                account.Email,
                email,
                StringComparison.OrdinalIgnoreCase))
        {
            return new RequestEmailChangeResult.Rejected();
        }

        var existing = await accounts.FindByEmailAsync(
            email,
            cancellationToken);

        if (existing is not null)
            return new RequestEmailChangeResult.Rejected();

        var requestId = account.RequestEmailChange(
            email,
            clock.GetUtcNow(),
            policy.EmailChangeLifetime);

        var expiresAt =
            account.CurrentEmailChangeRequest!.ExpiresAt;

        await challenges.IssueAsync(
            account.Id,
            email,
            EmailChallengePurpose.EmailChange,
            requestId,
            expiresAt,
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new RequestEmailChangeResult.Accepted(requestId);
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Common.Security;

public interface IEmailChallengeService
{
    Task IssueAsync(
        Guid userAccountId,
        string destinationEmail,
        EmailChallengePurpose purpose,
        Guid? relatedRequestId,
        DateTimeOffset expiresAt,
        CancellationToken cancellationToken);

    Task<bool> VerifyAndConsumeAsync(
        Guid userAccountId,
        string destinationEmail,
        EmailChallengePurpose purpose,
        Guid? relatedRequestId,
        string suppliedCode,
        DateTimeOffset now,
        CancellationToken cancellationToken);
}

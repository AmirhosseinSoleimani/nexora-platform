using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Application.Sessions.Create;
using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.OtpLogin.Confirm;

public sealed class LoginWithOtpHandler(
    IUserAccountRepository accounts,
    IEmailChallengeService challenges,
    CreateAuthenticationSessionHandler createSession,
    TimeProvider clock)
{
    public async Task<LoginWithOtpResult> HandleAsync(
        LoginWithOtpCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var account = await accounts.FindByEmailAsync(
            command.Email,
            cancellationToken);

        if (account is null ||
            account.Status != AccountStatus.Active)
        {
            return new LoginWithOtpResult.Rejected();
        }

        var verified = await challenges.VerifyAndConsumeAsync(
            account.Id,
            account.Email,
            EmailChallengePurpose.OtpLogin,
            null,
            command.Code,
            clock.GetUtcNow(),
            cancellationToken);

        if (!verified)
            return new LoginWithOtpResult.Rejected();

        var issued = await createSession.HandleAsync(
            new CreateAuthenticationSessionCommand(account.Id),
            cancellationToken);

        return new LoginWithOtpResult.Authenticated(
            issued.Credentials);
    }
}
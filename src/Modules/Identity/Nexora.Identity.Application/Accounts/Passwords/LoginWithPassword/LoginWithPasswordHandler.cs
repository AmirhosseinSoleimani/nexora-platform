using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Accounts.PasswordLogin;
using Nexora.Identity.Application.Accounts.Passwords.Contracts;
using Nexora.Identity.Application.Sessions.Create;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Passwords.LoginWithPassword;

public sealed class LoginWithPasswordHandler(
    IUserAccountRepository accounts,
    IPasswordHasher passwordHasher,
    CreateAuthenticationSessionHandler createSession)
{
    public async Task<LoginWithPasswordResult> HandleAsync(
        LoginWithPasswordCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var account = await accounts.FindByEmailAsync(
            command.Email,
            cancellationToken);

        var verification = passwordHasher.Verify(
            account?.PasswordCredential?.EncodedHash,
            command.Password);

        var verified = verification is
            PasswordCheckResult.Verified
            or PasswordCheckResult.VerifiedNeedsRehash;

        if (account is null ||
            !account.CanLoginWithPassword ||
            !verified)
        {
            return new LoginWithPasswordResult.Rejected();
        }

        var issued = await createSession.HandleAsync(
            new CreateAuthenticationSessionCommand(account.Id),
            cancellationToken);

        return new LoginWithPasswordResult.Authenticated(
            issued.Credentials);
    }
}

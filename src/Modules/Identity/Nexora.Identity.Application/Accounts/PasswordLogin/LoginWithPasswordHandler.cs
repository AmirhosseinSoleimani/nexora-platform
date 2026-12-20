using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Accounts.Passwords.Contracts;
using Nexora.Identity.Application.Sessions.Create;

namespace Nexora.Identity.Application.Accounts.PasswordLogin;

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

        var encodedHash =
            account?.PasswordCredential?.EncodedHash;

        var passwordResult = passwordHasher.Verify(
            encodedHash,
            command.Password);

        var verified = passwordResult is
            PasswordCheckResult.Verified
            or PasswordCheckResult.VerifiedNeedsRehash;

        if (account is null ||
            !account.CanLoginWithPassword ||
            !verified)
        {
            return new LoginWithPasswordResult.Rejected();
        }

        var sessionResult = await createSession.HandleAsync(
            new CreateAuthenticationSessionCommand(account.Id),
            cancellationToken);

        return new LoginWithPasswordResult.Authenticated(
            sessionResult.Credentials);
    }
}
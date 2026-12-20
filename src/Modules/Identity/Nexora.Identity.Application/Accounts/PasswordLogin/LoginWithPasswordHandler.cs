using Nexora.Identity.Application.Abstractions.Persistence;
using Nexora.Identity.Application.Abstractions.Security;
using Nexora.Identity.Application.Sessions.Create;

namespace Nexora.Identity.Application.Accounts.PasswordLogin;

public sealed class LoginWithPasswordHandler(
    IUserAccountRepository accounts,
    IPasswordHasher passwordHasher,
    AuthenticationSessionIssuer sessionIssuer)
{
    public async Task<LoginWithPasswordResult> HandleAsync(
        LoginWithPasswordCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var account = await accounts.FindByEmailAsync(
            command.Email,
            cancellationToken);

        var encodedHash = account?.PasswordCredential?.EncodedHash;

        var passwordResult = passwordHasher.Verify(
            encodedHash,
            command.Password);

        if (account is null ||
            !account.CanLoginWithPassword ||
            passwordResult == PasswordCheckResult.Invalid)
        {
            return new LoginWithPasswordResult.Rejected();
        }

        var credentials = await sessionIssuer.IssueAsync(
            account,
            cancellationToken);

        return new LoginWithPasswordResult.Authenticated(
            credentials);
    }
}
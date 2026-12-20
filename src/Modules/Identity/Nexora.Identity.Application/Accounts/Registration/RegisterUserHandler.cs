using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Accounts.Passwords.Contracts;
using Nexora.Identity.Application.Common.Configuration;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Domain.Accounts;
using System.Net.Mail;

namespace Nexora.Identity.Application.Accounts.Registration;

public sealed class RegisterUserHandler(
    IUserAccountRepository accounts,
    IPasswordHasher passwordHasher,
    IPasswordPolicy passwordPolicy,
    IEmailChallengeService emailChallenges,
    IIdentityUnitOfWork unitOfWork,
    IdentityEmailPolicy policy,
    TimeProvider clock)
{
    public async Task<RegisterUserResult> HandleAsync(
        RegisterUserCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (!MailAddress.TryCreate(
                command.Email, out var parsed) ||
            !string.Equals(
                parsed.Address,
                command.Email,
                StringComparison.OrdinalIgnoreCase))
        {
            return new RegisterUserResult.InvalidEmail();
        }

        if (command.Password is not null &&
            !await passwordPolicy.IsAcceptableAsync(
                command.Password,
                cancellationToken))
        {
            return new RegisterUserResult.WeakPassword();
        }

        var account = await accounts.FindByEmailAsync(
            command.Email,
            cancellationToken);

        if (account is not null)
            return new RegisterUserResult.Accepted();

        account = new UserAccount(command.Email);

        if (command.Password is not null)
        {
            account.SetInitialPassword(
                passwordHasher.Hash(command.Password),
                clock.GetUtcNow());
        }

        await accounts.AddAsync(account, cancellationToken);

        await emailChallenges.IssueAsync(
            account.Id,
            account.Email,
            EmailChallengePurpose.AccountVerification,
            null,
            clock.GetUtcNow().Add(policy.VerificationLifetime),
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new RegisterUserResult.Accepted();
    }
}

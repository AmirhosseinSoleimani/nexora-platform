using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Configuration;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Sessions.Contracts;
using Nexora.Identity.Application.Sessions.Shared;
using Nexora.Identity.Domain.Accounts;
using Nexora.Identity.Domain.Sessions;

namespace Nexora.Identity.Application.Sessions.Create;

public sealed class CreateAuthenticationSessionHandler(
    IUserAccountRepository accounts,
    IAuthenticationSessionRepository sessions,
    IIdentityUnitOfWork unitOfWork,
    IRefreshTokenGenerator refreshTokenGenerator,
    IRefreshTokenHasher refreshTokenHasher,
    IAccessTokenGenerator accessTokenGenerator,
    IdentitySessionPolicy policy,
    TimeProvider clock)
{
    public async Task<CreateAuthenticationSessionResult> HandleAsync(
        CreateAuthenticationSessionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var account = await accounts.GetByIdAsync(
            command.UserAccountId,
            cancellationToken);

        if (account is null ||
            account.Status != AccountStatus.Active)
        {
            throw new InvalidOperationException(
                "An active verified account is required.");
        }

        var now = clock.GetUtcNow();

        var session = new AuthenticationSession(
            account.Id,
            now,
            policy.SessionLifetime);

        var rawRefreshToken = refreshTokenGenerator.Generate();

        if (string.IsNullOrWhiteSpace(rawRefreshToken))
        {
            throw new InvalidOperationException(
                "Refresh token generation failed.");
        }

        var tokenHash = refreshTokenHasher.ComputeHash(
            rawRefreshToken);

        var refreshId = session.IssueInitialRefreshToken(
            tokenHash,
            now,
            policy.RefreshTokenLifetime);

        var refresh = session.RefreshTokens.Single(
            x => x.Id == refreshId);

        var access = accessTokenGenerator.Generate(
            account.Id,
            session.Id,
            now,
            session.ExpiresAt);

        AccessTokenGuard.EnsureValid(
            access,
            now,
            session.ExpiresAt);

        await sessions.AddAsync(
            session,
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateAuthenticationSessionResult(
            new SessionCredentials(
                session.Id,
                access.Value,
                access.ExpiresAt,
                rawRefreshToken,
                refresh.ExpiresAt,
                session.ExpiresAt));
    }
}

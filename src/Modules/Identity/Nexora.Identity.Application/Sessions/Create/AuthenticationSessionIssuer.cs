using Nexora.Identity.Application.Abstractions.Persistence;
using Nexora.Identity.Application.Abstractions.Security;
using Nexora.Identity.Application.Configuration;
using Nexora.Identity.Domain.Accounts;
using Nexora.Identity.Domain.Sessions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Create;

public sealed class AuthenticationSessionIssuer(
    IAuthenticationSessionRepository sessions,
    IIdentityUnitOfWork unitOfWork,
    IRefreshTokenGenerator refreshTokenGenerator,
    IRefreshTokenHasher refreshTokenHasher,
    IAccessTokenGenerator accessTokenGenerator,
    IdentitySessionPolicy policy,
    TimeProvider clock)
{
    internal async Task<SessionCredentials> IssueAsync(
        UserAccount authenticatedAccount,
        CancellationToken cancellationToken) 
    {
        if (authenticatedAccount.Status != AccountStatus.Active)
            throw new InvalidOperationException(
                "An active account is required.");

        if (policy.SessionLifetime <= TimeSpan.Zero || policy.RefreshTokenLifetime <= TimeSpan.Zero)
            throw new InvalidOperationException(
                "Session lifetime configuration is invalid.");

        var now = clock.GetUtcNow();

        var session = new AuthenticationSession(
            authenticatedAccount.Id,
            now,
            policy.SessionLifetime
            );

        var rawRefreshToken = refreshTokenGenerator.Generate();

        if (string.IsNullOrWhiteSpace(rawRefreshToken))
            throw new InvalidOperationException(
                "Refresh token generator returned an invalid token.");

        var refreshHash = refreshTokenHasher.ComputeHash(rawRefreshToken);

        var tokenId = session.IssueInitialRefreshToken(refreshHash, now, policy.RefreshTokenLifetime);

        var issuedRefreshToken = session.RefreshTokens.Single(
            x => x.Id == tokenId);

        var accessToken = accessTokenGenerator.Generate(
            authenticatedAccount.Id,
            session.Id,
            now);

        if (string.IsNullOrWhiteSpace(accessToken.value) ||
            accessToken.ExpiresAt <= now ||
            accessToken.ExpiresAt > session.ExpiresAt)
        {
            throw new InvalidOperationException(
                "Access token generation returned invalid credentials.");
        }

        await sessions.AddAsync(session, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new SessionCredentials(
            session.Id,
            accessToken.value,
            accessToken.ExpiresAt,
            rawRefreshToken,
            issuedRefreshToken.ExpiresAt);
    }
}

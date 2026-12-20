using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Configuration;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Sessions.Contracts;
using Nexora.Identity.Application.Sessions.SecurityEvents;
using Nexora.Identity.Application.Sessions.Shared;
using Nexora.Identity.Domain.Accounts;
using Nexora.Identity.Domain.Sessions;
namespace Nexora.Identity.Application.Sessions.Refresh;

public sealed class RefreshSessionHandler(
    IUserAccountRepository accounts,
    IAuthenticationSessionRepository sessions,
    IIdentityUnitOfWork unitOfWork,
    ISessionSecurityEventRepository securityEvents,
    IRefreshTokenGenerator refreshTokenGenerator,
    IRefreshTokenHasher refreshTokenHasher,
    IAccessTokenGenerator accessTokenGenerator,
    IdentitySessionPolicy policy,
    TimeProvider clock)
{
    public async Task<RefreshSessionResult> HandleAsync(
        RefreshSessionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.RefreshToken) ||
            command.RefreshToken.Length > 4096)
        {
            return RefreshSessionResult.Denied();
        }

        var now = clock.GetUtcNow();

        var presentedHash = refreshTokenHasher.ComputeHash(
            command.RefreshToken);

        var session =
            await sessions.FindByRefreshTokenHashAsync(
                presentedHash,
                cancellationToken);

        if (session is null)
            return RefreshSessionResult.Denied();

        var account = await accounts.GetByIdAsync(
            session.UserAccountId,
            cancellationToken);

        if (account is null ||
            account.Status != AccountStatus.Active)
        {
            if (session.Revoke(now))
            {
                await securityEvents.AddAsync(
                    new SessionSecurityEvent(
                        session.UserAccountId,
                        session.Id,
                        SessionSecurityEventKind
                            .DisabledAccountSessionRevoked,
                        now),
                    cancellationToken);

                await unitOfWork.SaveChangesAsync(
                    cancellationToken);
            }

            return RefreshSessionResult.Denied();
        }

        var inspection = session.InspectRefreshToken(
            presentedHash,
            now);

        if (inspection ==
            RefreshTokenInspectionResult.ReplayDetected)
        {
            return await RevokeReplayAsync(
                session,
                now,
                cancellationToken);
        }

        if (inspection != RefreshTokenInspectionResult.Ready)
            return RefreshSessionResult.Denied();

        var nextRawToken = refreshTokenGenerator.Generate();

        if (string.IsNullOrWhiteSpace(nextRawToken))
        {
            throw new InvalidOperationException(
                "Refresh token generation failed.");
        }

        var nextHash = refreshTokenHasher.ComputeHash(
            nextRawToken);

        var outcome = session.RotateRefreshToken(
            presentedHash,
            nextHash,
            now,
            policy.RefreshTokenLifetime);

        if (outcome ==
            RefreshTokenRotationResult.ReplayDetected)
        {
            return await RevokeReplayAsync(
                session,
                now,
                cancellationToken);
        }

        if (outcome != RefreshTokenRotationResult.Rotated)
            return RefreshSessionResult.Denied();

        var nextToken = session.RefreshTokens.Single(
            x => x.TokenHash == nextHash);

        var access = accessTokenGenerator.Generate(
            account.Id,
            session.Id,
            now,
            session.ExpiresAt);

        AccessTokenGuard.EnsureValid(
            access,
            now,
            session.ExpiresAt);

        // Persistence must enforce optimistic concurrency
        // so competing rotations cannot both succeed.
        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return RefreshSessionResult.Success(
            new SessionCredentials(
                session.Id,
                access.Value,
                access.ExpiresAt,
                nextRawToken,
                nextToken.ExpiresAt,
                session.ExpiresAt));
    }

    private async Task<RefreshSessionResult> RevokeReplayAsync(
        AuthenticationSession session,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        session.Revoke(now);

        await securityEvents.AddAsync(
            new SessionSecurityEvent(
                session.UserAccountId,
                session.Id,
                SessionSecurityEventKind.RefreshTokenReplayDetected,
                now),
            cancellationToken);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return RefreshSessionResult.Denied();
    }
}

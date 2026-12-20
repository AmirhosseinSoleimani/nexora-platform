using Nexora.Identity.Domain.Sessions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Contracts;

public interface IAuthenticationSessionRepository
{
    Task<AuthenticationSession?> GetByIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken);

    Task<AuthenticationSession?> FindByRefreshTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<AuthenticationSession>> GetActiveByAccountIdAsync(
        Guid userAccountId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    Task AddAsync(
        AuthenticationSession session,
        CancellationToken cancellationToken);
}

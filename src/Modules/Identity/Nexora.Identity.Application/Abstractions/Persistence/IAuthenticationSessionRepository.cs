using Nexora.Identity.Domain.Sessions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Abstractions.Persistence;

public interface IAuthenticationSessionRepository
{
    Task<AuthenticationSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<AuthenticationSession?> FindRefreshTokenHashAsync(string tokenHash, CancellationToken cancellationToken);
    Task<IReadOnlyList<AuthenticationSession>> GetActiveByAccountIdAsync(Guid userAccountId, DateTimeOffset now, CancellationToken cancellationToken);
    Task AddAsync(AuthenticationSession session, CancellationToken cancellationToken);
}

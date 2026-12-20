using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Contracts;

public interface IUserAccountRepository
{
    Task<UserAccount?> GetByIdAsync(
        Guid userAccountId,
        CancellationToken cancellationToken);

    Task<UserAccount?> FindByEmailAsync(
        string email,
        CancellationToken cancellationToken);

    Task AddAsync(
        UserAccount account,
        CancellationToken cancellationToken);
}

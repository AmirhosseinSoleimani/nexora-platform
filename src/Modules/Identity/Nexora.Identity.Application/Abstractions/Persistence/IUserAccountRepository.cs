using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Abstractions.Persistence;

public interface IUserAccountRepository
{
    Task<UserAccount> GetByIdUser(Guid id, CancellationToken cancellationToken);
    Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken);
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Common.Persistence;

public interface IIdentityUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken);
}

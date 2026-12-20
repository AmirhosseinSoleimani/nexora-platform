using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Common.Security;

public interface IAccountAdministrationAuthorizer
{
    Task<bool> CanReactivateAsync(
        Guid actorUserAccountId,
        Guid targetUserAccountId,
        CancellationToken cancellationToken);
}

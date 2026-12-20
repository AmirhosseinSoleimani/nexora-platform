using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Common.Security;

public interface IAuthenticatedSessionContext
{
    Guid UserAccountId { get; }

    Guid SessionId { get; }
}

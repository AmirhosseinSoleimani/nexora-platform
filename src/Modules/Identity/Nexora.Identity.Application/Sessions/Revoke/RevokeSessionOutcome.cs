using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Revoke;

public enum RevokeSessionOutcome
{
    Revoked = 1,
    AlreadyInactive = 2,
    NotFound = 3
}

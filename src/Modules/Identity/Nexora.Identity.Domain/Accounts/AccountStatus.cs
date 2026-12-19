using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Domain.Accounts;

public enum AccountStatus
{
    PendingVerification = 1,
    Active = 2,
    Disabled = 3
}
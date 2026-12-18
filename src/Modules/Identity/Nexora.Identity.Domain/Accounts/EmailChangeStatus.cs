using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Domain.Accounts;

public enum EmailChangeStatus
{
    Pending = 1,
    Cancelled = 2,
    Confirmed = 3
}

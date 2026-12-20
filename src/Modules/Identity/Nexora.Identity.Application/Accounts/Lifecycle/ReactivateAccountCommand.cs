using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Lifecycle;

public sealed record ReactivateAccountCommand(
    Guid TargetUserAccountId);

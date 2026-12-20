using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.EmailChanges.Cancel;

public sealed record CancelEmailChangeCommand(
    Guid RequestId);

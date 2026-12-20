using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.EmailChanges.Request;

public sealed record RequestEmailChangeCommand(string NewEmail);

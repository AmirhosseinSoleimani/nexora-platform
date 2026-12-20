using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.PasswordRecovery.Request;

public sealed record RequestPasswordResetCommand(string Email);

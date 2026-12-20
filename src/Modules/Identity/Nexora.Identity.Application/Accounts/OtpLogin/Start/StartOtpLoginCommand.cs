using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.OtpLogin.Start;

public sealed record StartOtpLoginCommand(string Email);

using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Common.Security;

public enum EmailChallengePurpose
{
    AccountVerification = 1,
    EmailChange = 2,
    OtpLogin = 3,
    PasswordReset = 4
}

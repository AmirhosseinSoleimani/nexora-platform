using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Passwords.Contracts;

public enum PasswordCheckResult
{
    Invalid = 0,
    Verified = 1,
    VerifiedNeedsRehash = 2
}

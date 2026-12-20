using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Abstractions.Security;


public enum PasswordCheckResult
{
    Invalid = 0,
    Verified = 1,
    VerifiedNeedsRehash = 3
}

public interface IPasswordHasher
{
    PasswordCheckResult Verify(string? encodedHash, string suppliedPassword);
}

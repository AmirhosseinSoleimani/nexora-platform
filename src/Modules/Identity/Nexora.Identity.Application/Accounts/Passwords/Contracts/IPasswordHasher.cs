using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Passwords.Contracts;

public interface IPasswordHasher
{
    string Hash(string rawPassword);

    PasswordCheckResult Verify(
        string? encodedHash,
        string suppliedPassword);
}

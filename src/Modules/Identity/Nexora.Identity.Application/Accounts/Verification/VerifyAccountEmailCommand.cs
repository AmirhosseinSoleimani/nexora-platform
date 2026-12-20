using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Verification;

public sealed class VerifyAccountEmailCommand
{
    public string Email { get; }

    public string Code { get; }

    public VerifyAccountEmailCommand(
        string email,
        string code)
    {
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(code);

        Email = email.Trim();
        Code = code;
    }

    public override string ToString()
        => "VerifyAccountEmailCommand [REDACTED]";
}

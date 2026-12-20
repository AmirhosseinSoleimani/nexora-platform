using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.OtpLogin.Confirm;

public sealed class LoginWithOtpCommand
{
    public string Email { get; }

    public string Code { get; }

    public LoginWithOtpCommand(
        string email,
        string code)
    {
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(code);

        Email = email.Trim();
        Code = code;
    }

    public override string ToString()
        => "LoginWithOtpCommand [REDACTED]";
}
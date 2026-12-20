using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.PasswordLogin;

public sealed class LoginWithPasswordCommand
{
    public string Email { get; }
    public string Password { get; }

    public LoginWithPasswordCommand(string email, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        Email = email.Trim();
        Password = password;
    }

    public override string ToString() => "LoginWithPasswordCommand [REDACTED]";
}

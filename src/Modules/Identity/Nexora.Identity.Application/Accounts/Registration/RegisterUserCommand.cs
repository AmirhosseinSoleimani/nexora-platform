using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Registration;

public sealed class RegisterUserCommand
{
    public string Email { get; }

    public string? Password { get; }

    public RegisterUserCommand(
        string email,
        string? password = null)
    {
        ArgumentNullException.ThrowIfNull(email);

        Email = email.Trim();
        Password = password;
    }

    public override string ToString()
        => "RegisterUserCommand [REDACTED]";
}

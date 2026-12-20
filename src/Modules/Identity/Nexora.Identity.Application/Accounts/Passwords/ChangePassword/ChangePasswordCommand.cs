using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Passwords.ChangePassword;

public sealed class ChangePasswordCommand
{
    public string CurrentPassword { get; }

    public string NewPassword { get; }

    public ChangePasswordCommand(
        string currentPassword,
        string newPassword)
    {
        ArgumentNullException.ThrowIfNull(currentPassword);
        ArgumentNullException.ThrowIfNull(newPassword);

        CurrentPassword = currentPassword;
        NewPassword = newPassword;
    }

    public override string ToString()
        => "ChangePasswordCommand [REDACTED]";
}

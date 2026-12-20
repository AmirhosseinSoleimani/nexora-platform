using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Passwords.SetInitialPassword;

public sealed class SetInitialPasswordCommand
{
    public string NewPassword { get; }

    public SetInitialPasswordCommand(string newPassword)
    {
        ArgumentNullException.ThrowIfNull(newPassword);

        NewPassword = newPassword;
    }

    public override string ToString()
        => "SetInitialPasswordCommand [REDACTED]";
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.PasswordRecovery.Confirm;

public sealed class ConfirmPasswordResetCommand
{
    public string Email { get; }

    public string Code { get; }

    public string NewPassword { get; }

    public ConfirmPasswordResetCommand(
        string email,
        string code,
        string newPassword)
    {
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(newPassword);

        Email = email.Trim();
        Code = code;
        NewPassword = newPassword;
    }

    public override string ToString()
        => "ConfirmPasswordResetCommand [REDACTED]";
}

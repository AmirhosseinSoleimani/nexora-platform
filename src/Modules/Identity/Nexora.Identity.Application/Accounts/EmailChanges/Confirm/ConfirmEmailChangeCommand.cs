using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.EmailChanges.Confirm;

public sealed class ConfirmEmailChangeCommand
{
    public Guid RequestId { get; }

    public string Code { get; }

    public ConfirmEmailChangeCommand(
        Guid requestId,
        string code)
    {
        ArgumentNullException.ThrowIfNull(code);

        RequestId = requestId;
        Code = code;
    }

    public override string ToString()
        => "ConfirmEmailChangeCommand [REDACTED]";
}

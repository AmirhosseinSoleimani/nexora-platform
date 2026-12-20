using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Refresh;

public sealed class RefreshSessionCommand
{
    public string RefreshToken { get; }

    public RefreshSessionCommand(string refreshToken)
    {
        ArgumentNullException.ThrowIfNull(refreshToken);

        RefreshToken = refreshToken;
    }

    public override string ToString()
        => "RefreshSessionCommand [REDACTED]";
}

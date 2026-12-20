using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Contracts;

public sealed record IssuedAccessToken(
    string Value,
    DateTimeOffset ExpiresAt)
{
    public override string ToString()
        => "IssuedAccessToken [REDACTED]";
}

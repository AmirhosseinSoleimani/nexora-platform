using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Shared;

public sealed record SessionCredentials(
    Guid SessionId,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt,
    DateTimeOffset SessionExpiresAt)
{
    public override string ToString()
        => "SessionCredentials [REDACTED]";
}

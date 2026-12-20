using Nexora.Identity.Application.Sessions.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Shared;

internal static class AccessTokenGuard
{
    internal static void EnsureValid(
        IssuedAccessToken accessToken,
        DateTimeOffset now,
        DateTimeOffset sessionExpiresAt)
    {
        ArgumentNullException.ThrowIfNull(accessToken);

        if (string.IsNullOrWhiteSpace(accessToken.Value) ||
            accessToken.ExpiresAt <= now ||
            accessToken.ExpiresAt > sessionExpiresAt)
        {
            throw new InvalidOperationException(
                "Access token generator returned invalid credentials.");
        }
    }
}

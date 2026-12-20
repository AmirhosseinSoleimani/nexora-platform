using Nexora.Identity.Application.Sessions.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Refresh;

public sealed record RefreshSessionResult
{
    public RefreshSessionOutcome Outcome { get; }

    public SessionCredentials? Credentials { get; }

    private RefreshSessionResult(
        RefreshSessionOutcome outcome,
        SessionCredentials? credentials)
    {
        Outcome = outcome;
        Credentials = credentials;
    }

    public static RefreshSessionResult Denied()
        => new(RefreshSessionOutcome.Denied, null);

    public static RefreshSessionResult Success(
        SessionCredentials credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);

        return new RefreshSessionResult(
            RefreshSessionOutcome.Succeeded,
            credentials);
    }

    public override string ToString()
        => $"RefreshSessionResult: {Outcome} [REDACTED]";
}
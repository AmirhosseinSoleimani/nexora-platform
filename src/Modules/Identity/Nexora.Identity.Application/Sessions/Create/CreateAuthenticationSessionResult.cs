using Nexora.Identity.Application.Sessions.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Create;

public sealed record CreateAuthenticationSessionResult
{
    public SessionCredentials Credentials { get; }

    public CreateAuthenticationSessionResult(
        SessionCredentials credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);

        Credentials = credentials;
    }

    public override string ToString()
        => "CreateAuthenticationSessionResult [REDACTED]";
}

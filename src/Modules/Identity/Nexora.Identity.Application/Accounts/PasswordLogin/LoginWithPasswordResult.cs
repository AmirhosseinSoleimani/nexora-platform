using Nexora.Identity.Application.Sessions.Create;
using Nexora.Identity.Application.Sessions.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.PasswordLogin;

public abstract record LoginWithPasswordResult
{
    public sealed record Rejected : LoginWithPasswordResult;

    public sealed record Authenticated(
        SessionCredentials Credentials
    ) : LoginWithPasswordResult
    {
        public override string ToString()
            => "Authenticated [REDACTED]";
    }
}
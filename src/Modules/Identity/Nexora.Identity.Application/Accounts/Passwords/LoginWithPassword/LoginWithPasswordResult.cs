using Nexora.Identity.Application.Sessions.Create;
using Nexora.Identity.Application.Sessions.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Passwords.LoginWithPassword;

public abstract record LoginWithPasswordResult
{
    public sealed record Rejected : LoginWithPasswordResult;

    public sealed record Authenticated : LoginWithPasswordResult
    {
        public SessionCredentials Credentials { get; }

        public Authenticated(SessionCredentials credentials)
        {
            ArgumentNullException.ThrowIfNull(credentials);

            Credentials = credentials;
        }

        public override string ToString()
            => "Authenticated [REDACTED]";
    }
}

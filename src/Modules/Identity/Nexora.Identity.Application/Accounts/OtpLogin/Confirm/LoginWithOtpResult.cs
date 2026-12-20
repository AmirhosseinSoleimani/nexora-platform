using Nexora.Identity.Application.Sessions.Create;
using Nexora.Identity.Application.Sessions.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.OtpLogin.Confirm;

public abstract record LoginWithOtpResult
{
    public sealed record Rejected : LoginWithOtpResult;

    public sealed record Authenticated : LoginWithOtpResult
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

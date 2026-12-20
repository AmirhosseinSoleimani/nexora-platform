using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Registration;

public abstract record RegisterUserResult
{
    public sealed record Accepted : RegisterUserResult;

    public sealed record InvalidEmail : RegisterUserResult;

    public sealed record WeakPassword : RegisterUserResult;
}
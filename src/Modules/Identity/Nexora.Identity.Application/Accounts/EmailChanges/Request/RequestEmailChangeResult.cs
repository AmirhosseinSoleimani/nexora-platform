using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.EmailChanges.Request;

public abstract record RequestEmailChangeResult
{
    public sealed record Rejected : RequestEmailChangeResult;

    public sealed record Accepted(
        Guid RequestId
    ) : RequestEmailChangeResult;
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Revoke;

public sealed record RevokeSessionCommand(
    Guid SessionId);

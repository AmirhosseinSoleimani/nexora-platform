using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.GetActive;

public sealed record ActiveSessionDto(
    Guid SessionId,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    bool IsCurrent);

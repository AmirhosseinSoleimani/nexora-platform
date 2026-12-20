using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.SecurityEvents;

public sealed record SessionSecurityEvent(
    Guid UserAccountId,
    Guid SessionId,
    SessionSecurityEventKind Kind,
    DateTimeOffset OccurredAt);

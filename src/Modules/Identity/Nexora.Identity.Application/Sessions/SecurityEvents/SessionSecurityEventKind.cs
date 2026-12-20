using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.SecurityEvents;

public enum SessionSecurityEventKind
{
    RefreshTokenReplayDetected = 1,
    DisabledAccountSessionRevoked = 2
}

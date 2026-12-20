using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Domain.Sessions;

public enum RefreshTokenInspectionResult
{
    Ready = 1,
    InvalidToken = 2,
    ExpiredToken = 3,
    ReplayDetected = 4,
    SessionInactive = 5
}

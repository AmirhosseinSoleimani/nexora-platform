using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Configuration;

public sealed record IdentitySessionPolicy(TimeSpan SessionLifetime, TimeSpan RefreshTokenLifetime);

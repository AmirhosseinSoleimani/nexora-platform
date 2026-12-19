using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Abstractions.Security;

public interface IAccessTokenGenerator
{
    IssuedAccessToken Generate(Guid userAccountId, Guid sessionId, DateTimeOffset isssuedAt);
}

public sealed record IssuedAccessToken(string value, DateTimeOffset ExpiresAt);

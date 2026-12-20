using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Contracts;

public interface IAccessTokenGenerator
{
    IssuedAccessToken Generate(
        Guid userAccountId,
        Guid sessionId,
        DateTimeOffset issuedAt,
        DateTimeOffset sessionExpiresAt);
}

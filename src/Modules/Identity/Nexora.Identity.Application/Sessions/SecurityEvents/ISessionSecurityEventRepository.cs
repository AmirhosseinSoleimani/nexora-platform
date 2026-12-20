using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.SecurityEvents;

public interface ISessionSecurityEventRepository
{
    Task AddAsync(
        SessionSecurityEvent securityEvent,
        CancellationToken cancellationToken);
}

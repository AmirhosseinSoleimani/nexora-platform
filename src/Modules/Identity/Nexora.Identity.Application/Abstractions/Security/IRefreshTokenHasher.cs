using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Abstractions.Security;

public interface IRefreshTokenHasher
{
    string ComputeHash(string rawToken);
}

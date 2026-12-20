using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Accounts.Passwords.Contracts;

public interface IPasswordPolicy
{
    Task<bool> IsAcceptableAsync(
        string rawPassword,
        CancellationToken cancellationToken);
}

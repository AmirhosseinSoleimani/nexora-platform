using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Create;

public sealed class CreateAuthenticationSessionCommand
{
    public Guid UserAccountId { get; }

    internal CreateAuthenticationSessionCommand(
        Guid verifiedUserAccountId)
    {
        if (verifiedUserAccountId == Guid.Empty)
        {
            throw new ArgumentException(
                "Verified account ID is required.",
                nameof(verifiedUserAccountId));
        }

        UserAccountId = verifiedUserAccountId;
    }
}

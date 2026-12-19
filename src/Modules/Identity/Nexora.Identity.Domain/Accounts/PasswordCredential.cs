using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Domain.Accounts;

public sealed record PasswordCredential
{
    public string EncodedHash { get; }
    public DateTimeOffset SetAt { get; }

    public PasswordCredential(
        string encodeHash,
        DateTimeOffset setAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(encodeHash);

        if (setAt == default)
            throw new ArgumentOutOfRangeException(
                nameof(setAt),
                "Password set time is required.");

        EncodedHash = encodeHash;
        SetAt = setAt.ToUniversalTime();
    }

    public override string ToString() => "PasswordCredential [REDACTED]";

}

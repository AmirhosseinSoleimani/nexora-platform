using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Domain.Accounts;

public sealed class EmailChangeRequest
{
    internal EmailChangeRequest(
        string newEmail,
        DateTimeOffset requestedAt,
        TimeSpan lifeTime)
    {
        if (lifeTime <= TimeSpan.Zero) 
            throw new ArgumentOutOfRangeException(nameof(lifeTime));

        Id = Guid.NewGuid();
        NewEmail = newEmail;
        RequestedAt = requestedAt;
        ExpiresAt = RequestedAt.Add(lifeTime);
        Status = EmailChangeStatus.Pending;
    }

    public Guid Id { get; private set; }
    public string NewEmail { get; private set; }
    public DateTimeOffset RequestedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public EmailChangeStatus Status { get; private set; }

    internal void Cancel()
    {
        if (Status != EmailChangeStatus.Pending)
            throw new InvalidOperationException(
                "Only pending requests can be cancelled.");

        Status = EmailChangeStatus.Cancelled;
    }

    internal void Confirm(DateTimeOffset verifiedAt) 
    {
        if (Status != EmailChangeStatus.Pending)
            throw new InvalidOperationException(
                "Email change request is not pending.");

        if (verifiedAt >= ExpiresAt || verifiedAt < RequestedAt)
        {
            throw new InvalidOperationException(
                "Email change request has expired.");
        }

        Status = EmailChangeStatus.Confirmed;
    }

}

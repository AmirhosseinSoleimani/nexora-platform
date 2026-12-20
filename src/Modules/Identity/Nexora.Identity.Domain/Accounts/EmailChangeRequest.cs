using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Domain.Accounts;

public sealed class EmailChangeRequest
{
    private EmailChangeRequest()
    {

    }

    internal EmailChangeRequest(
        string newEmail,
        DateTimeOffset requestedAt,
        TimeSpan lifetime)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newEmail);

        if (requestedAt == default)
        {
            throw new ArgumentOutOfRangeException(
                nameof(requestedAt));
        }

        if (lifetime <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(lifetime));
        }

        Id = Guid.NewGuid();
        NewEmail = newEmail.Trim();
        RequestedAt = requestedAt.ToUniversalTime();
        ExpiresAt = RequestedAt.Add(lifetime);
        Status = EmailChangeStatus.Pending;
    }

    public Guid Id { get; private set; }

    public string NewEmail { get; private set; } = null!;

    public DateTimeOffset RequestedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public EmailChangeStatus Status { get; private set; }

    internal void Cancel()
    {
        if (Status != EmailChangeStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending email change requests can be cancelled.");
        }

        Status = EmailChangeStatus.Cancelled;
    }

    internal void Confirm(DateTimeOffset verifiedAt)
    {
        if (Status != EmailChangeStatus.Pending)
        {
            throw new InvalidOperationException(
                "Email change request is not pending.");
        }

        if (verifiedAt < RequestedAt ||
            verifiedAt >= ExpiresAt)
        {
            throw new InvalidOperationException(
                "Email change request has expired or is not yet valid.");
        }

        Status = EmailChangeStatus.Confirmed;
    }
}

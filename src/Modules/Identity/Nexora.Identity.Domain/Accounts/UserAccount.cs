namespace Nexora.Identity.Domain.Accounts;

public sealed class UserAccount
{
    public UserAccount(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        Id = Guid.NewGuid();
        Email = email.Trim();
        Status = AccountStatus.PendingVerification;
        CreatedAt = DateTimeOffset.UtcNow;
    }
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public AccountStatus Status { get; private set;  }
    public DateTimeOffset? EmailVerifiedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public EmailChangeRequest? CurrentEmailChangeRequest { get; private set; }
    public void MarkEmailAsVerified()
    {
        if (Status != AccountStatus.PendingVerification)
        {
            throw new InvalidOperationException(
                "Account is not pending verification."
                );
        }
        Status = AccountStatus.Active;
        EmailVerifiedAt = DateTimeOffset.UtcNow;
    }
    public void Disable()
    {
        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException(
                "Only active accounts can be disabled.");
        }
        CurrentEmailChangeRequest?.Cancel();
        CurrentEmailChangeRequest = null;
        Status = AccountStatus.Disabled;
    }
    public void Reactivate()
    {
        if (Status != AccountStatus.Disabled)
        {
            throw new InvalidOperationException(
                "Only disabled accounts can be reactivated.");
        }
        if (EmailVerifiedAt is null)
        {
            throw new InvalidOperationException(
                "Email must be verified before reactivation.");
        }
        Status = AccountStatus.Active;
    }
    public Guid RequestEmailChange(
        string newEmail,
        DateTimeOffset now,
        TimeSpan lifeTime)
    {
        if (Status != AccountStatus.Active)
            throw new InvalidOperationException(
                "Only active accounts can change their email.");

        ArgumentException.ThrowIfNullOrWhiteSpace(newEmail);

        var candidate = newEmail.Trim();

        if (string.Equals(
            Email,
            candidate,
            StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "New email must differ from current eamil.");

        var newRequest = new EmailChangeRequest(
            candidate,
            now,
            lifeTime
            );

        CurrentEmailChangeRequest?.Cancel();
        CurrentEmailChangeRequest = newRequest;

        return newRequest.Id;

    }

    public void ApplyVerifiedEmailChange(
        Guid requestId,
        DateTimeOffset verifiedAt)
    {
        if (Status != AccountStatus.Active)
            throw new InvalidOperationException(
                "Only active accounts can confirm email changes.");

        var request = CurrentEmailChangeRequest;

        if (request is null || request.Id != requestId)
            throw new InvalidOperationException(
                "Email change request was not found.");

        request.Confirm(verifiedAt);

        Email = request.NewEmail;
        EmailVerifiedAt = verifiedAt;
        CurrentEmailChangeRequest = null;
    }

    public void CancelEmailChange(Guid requestId)
    {
        var request = CurrentEmailChangeRequest;

        if (request is null || request.Id != requestId)
            throw new InvalidOperationException(
                "Email change request was not found.");

        request.Cancel();
        CurrentEmailChangeRequest = null;
    }
}

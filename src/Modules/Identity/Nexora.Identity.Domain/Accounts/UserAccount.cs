namespace Nexora.Identity.Domain.Accounts;

public sealed class UserAccount
{
    private UserAccount()
    {
    }

    public UserAccount(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        Id = Guid.NewGuid();
        Email = email.Trim();
        Status = AccountStatus.PendingVerification;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string Email { get; private set; } = null!;

    public AccountStatus Status { get; private set; }

    public DateTimeOffset? EmailVerifiedAt { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public EmailChangeRequest? CurrentEmailChangeRequest
    {
        get;
        private set;
    }

    public PasswordCredential? PasswordCredential
    {
        get;
        private set;
    }

    public bool HasPassword =>
        PasswordCredential is not null;

    public bool CanLoginWithPassword =>
        Status == AccountStatus.Active && HasPassword;

    // Account lifecycle

    public void MarkEmailAsVerified()
    {
        if (Status != AccountStatus.PendingVerification)
        {
            throw new InvalidOperationException(
                "Account is not pending verification.");
        }

        EmailVerifiedAt = DateTimeOffset.UtcNow;
        Status = AccountStatus.Active;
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

    // Password lifecycle

    public void SetInitialPassword(
        string encodedHash,
        DateTimeOffset setAt)
    {
        if (Status == AccountStatus.Disabled)
        {
            throw new InvalidOperationException(
                "Disabled accounts cannot set a password.");
        }

        if (HasPassword)
        {
            throw new InvalidOperationException(
                "Account already has a password.");
        }

        PasswordCredential = new PasswordCredential(
            encodedHash,
            setAt);
    }

    public void ChangePassword(
        string encodedHash,
        DateTimeOffset changedAt)
    {
        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException(
                "Only active accounts can change their password.");
        }

        var current = PasswordCredential;

        if (current is null)
        {
            throw new InvalidOperationException(
                "Account does not have a password.");
        }

        var replacement = new PasswordCredential(
            encodedHash,
            changedAt);

        if (replacement.SetAt < current.SetAt)
        {
            throw new InvalidOperationException(
                "Password change time cannot precede the current password set time.");
        }

        if (string.Equals(
            current.EncodedHash,
            replacement.EncodedHash,
            StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "New password credential must differ from the current credential.");
        }

        PasswordCredential = replacement;
    }

    // Email change lifecycle

    public Guid RequestEmailChange(
        string newEmail,
        DateTimeOffset now,
        TimeSpan lifetime)
    {
        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException(
                "Only active accounts can change their email.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(newEmail);

        var candidate = newEmail.Trim();

        if (string.Equals(
            Email,
            candidate,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "New email must differ from current email.");
        }

        var newRequest = new EmailChangeRequest(
            candidate,
            now,
            lifetime);

        CurrentEmailChangeRequest?.Cancel();

        CurrentEmailChangeRequest = newRequest;

        return newRequest.Id;
    }

    public void ApplyVerifiedEmailChange(
        Guid requestId,
        DateTimeOffset verifiedAt)
    {
        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException(
                "Only active accounts can confirm email changes.");
        }

        var request = CurrentEmailChangeRequest;

        if (request is null || request.Id != requestId)
        {
            throw new InvalidOperationException(
                "Email change request was not found.");
        }

        request.Confirm(verifiedAt);

        Email = request.NewEmail;
        EmailVerifiedAt = verifiedAt.ToUniversalTime();

        CurrentEmailChangeRequest = null;
    }

    public void CancelEmailChange(Guid requestId)
    {
        var request = CurrentEmailChangeRequest;

        if (request is null || request.Id != requestId)
        {
            throw new InvalidOperationException(
                "Email change request was not found.");
        }

        request.Cancel();

        CurrentEmailChangeRequest = null;
    }
}

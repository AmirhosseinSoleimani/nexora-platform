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
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public AccountStatus Status { get; private set;  }
    public DateTimeOffset? EmailVerifiedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}

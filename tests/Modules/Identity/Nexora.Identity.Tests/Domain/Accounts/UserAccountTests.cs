using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Tests.Domain.Accounts;

public sealed class UserAccountTests
{
    [Fact]
    public void Constructor_ShouldCreatePendingAccount()
    {
        var account = new UserAccount("test@example.com");
        Assert.NotEqual(Guid.Empty, account.Id);
        Assert.Equal("test@example.com", account.Email);
        Assert.Equal(AccountStatus.PendingVerification, account.Status);
        Assert.Null(account.EmailVerifiedAt);
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        var first = new UserAccount("test1@example.com");
        var second = new UserAccount("test2@example.com");

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Constructor_ShouldTrimEmail()
    {
        var account = new UserAccount("  test@example.com  ");

        Assert.Equal("test@example.com", account.Email);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_ShouldRejectEmptyEmail(string? email)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new UserAccount(email!));
    }

    [Fact]
    public void Constructor_ShouldSetUtcCreationTime()
    {
        var before = DateTimeOffset.UtcNow;

        var account = new UserAccount("test@example.com");

        var after = DateTimeOffset.UtcNow;

        Assert.InRange(account.CreatedAt, before, after);
        Assert.Equal(TimeSpan.Zero, account.CreatedAt.Offset);
    }

    [Fact]
    public void MarkEmailAsVerified_ShouldActivatePendingAccount()
    {
        var account = new UserAccount("test@example.com");
        var before = DateTimeOffset.UtcNow;

        account.MarkEmailAsVerified();

        var after = DateTimeOffset.UtcNow;

        Assert.Equal(AccountStatus.Active, account.Status);
        Assert.NotNull(account.EmailVerifiedAt);
        Assert.InRange(account.EmailVerifiedAt.Value, before, after);

    }

    [Fact]  
    public void MarkEmailAsVerified_ShouldRejectAlreadyActiveAccount()
    {
        var account = CreateActiveAccount();
        var orginalVerificationTime = account.EmailVerifiedAt;

        Assert.Throws<InvalidOperationException>(
            () => account.MarkEmailAsVerified());

        Assert.Equal(AccountStatus.Active, account.Status);
        Assert.Equal(orginalVerificationTime, account.EmailVerifiedAt);
    }

    [Fact]
    public void MarkEmailAsVerified_ShouldRejectDisabledAccount()
    {
        var account = CreateActiveAccount();
        account.Disable();
        var orginalVerificationTime = account.EmailVerifiedAt;

        Assert.Throws<InvalidOperationException>(
            () => account.MarkEmailAsVerified());

        Assert.Equal(AccountStatus.Disabled, account.Status);
        Assert.Equal(orginalVerificationTime, account.EmailVerifiedAt);
    }

    [Fact]
    public void Disable_ShouldDisableActiveAccount()
    {
        var account = CreateActiveAccount();
        var originalVerificationTime = account.EmailVerifiedAt;

        account.Disable();

        Assert.Equal(AccountStatus.Disabled, account.Status);
        Assert.Equal(originalVerificationTime, account.EmailVerifiedAt);
    }

    [Fact]
    public void Disable_ShouldRejectPendingAccount()
    {
        var account = new UserAccount("test@example.com");

        Assert.Throws<InvalidOperationException>(
            () => account.Disable());

        Assert.Equal(AccountStatus.PendingVerification, account.Status);
        Assert.Null(account.EmailVerifiedAt);
    }

    [Fact]
    public void Disable_ShouldRejectAlreadyDisabledAccount()
    {
        var account = CreateActiveAccount();
        account.Disable();

        Assert.Throws<InvalidOperationException>(
            () => account.Disable());

        Assert.Equal(AccountStatus.Disabled, account.Status);
    }

    [Fact]
    public void Reactivate_ShouldActivateDisabledAccount()
    {
        var account = CreateActiveAccount();
        account.Disable();

        var originalVerificationTime = account.EmailVerifiedAt;

        account.Reactivate();

        Assert.Equal(AccountStatus.Active, account.Status);
        Assert.Equal(originalVerificationTime, account.EmailVerifiedAt);
    }

    [Fact]
    public void Reactivate_ShouldRejectPendingAccount()
    {
        var account = new UserAccount("ali@example.com");

        Assert.Throws<InvalidOperationException>(
            () => account.Reactivate());

        Assert.Equal(AccountStatus.PendingVerification, account.Status);
        Assert.Null(account.EmailVerifiedAt);
    }


    [Fact]
    public void Reactivate_ShouldRejectActiveAccount()
    {
        var account = CreateActiveAccount();

        Assert.Throws<InvalidOperationException>(
            () => account.Reactivate());

        Assert.Equal(AccountStatus.Active, account.Status);
    }

    [Fact]
    public void AccountLifecycle_ShouldPreserveIdentityAndVerification()
    {
        var account = new UserAccount("test@example.com");

        var originalId = account.Id;
        var originalCreatedAt = account.CreatedAt;

        account.MarkEmailAsVerified();

        var verifiedAt = account.EmailVerifiedAt;

        account.Disable();
        account.Reactivate();

        Assert.Equal(originalId, account.Id);
        Assert.Equal(originalCreatedAt, account.CreatedAt);
        Assert.Equal(verifiedAt, account.EmailVerifiedAt);
        Assert.Equal(AccountStatus.Active, account.Status);
    }

    private static UserAccount CreateActiveAccount()
    {
        var account = new UserAccount("test@example.com");
        account.MarkEmailAsVerified();

        return account;
    }
}

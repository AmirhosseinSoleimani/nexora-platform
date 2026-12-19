using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Tests.Domain.Accounts;

public sealed class UserAccountPasswordTests
{
    private const string FirstHash = "encoded-hash-1";
    private const string SecondHash = "encoded-hash-2";

    [Fact]
    public void Constructor_ShouldCreateAccountWithoutPassword()
    {
        var account = new UserAccount("ali@example.com");

        Assert.Null(account.PasswordCredential);
        Assert.False(account.HasPassword);
        Assert.False(account.CanLoginWithPassword);
    }

    [Fact]
    public void SetInitialPassword_ShouldAllowPendingAccount()
    {
        var account = new UserAccount("ali@example.com");
        var setAt = account.CreatedAt;

        account.SetInitialPassword(FirstHash, setAt);

        Assert.True(account.HasPassword);
        Assert.NotNull(account.PasswordCredential);
        Assert.Equal(
            FirstHash,
            account.PasswordCredential.EncodedHash);
        Assert.Equal(setAt, account.PasswordCredential.SetAt);

        Assert.Equal(
            AccountStatus.PendingVerification,
            account.Status);

        Assert.False(account.CanLoginWithPassword);
    }

    [Fact]
    public void SetInitialPassword_ShouldAllowActiveOtpOnlyAccount()
    {
        var account = CreateActiveOtpOnlyAccount();
        var setAt = account.CreatedAt.AddMinutes(1);

        account.SetInitialPassword(FirstHash, setAt);

        Assert.True(account.HasPassword);
        Assert.True(account.CanLoginWithPassword);
        Assert.Equal(
            FirstHash,
            account.PasswordCredential!.EncodedHash);
    }

    [Fact]
    public void SetInitialPassword_ShouldNormalizeTimestampToUtc()
    {
        var account = new UserAccount("ali@example.com");

        var utcTime = account.CreatedAt.AddMinutes(1);

        var localTime = utcTime.ToOffset(
            TimeSpan.FromHours(3.5));

        account.SetInitialPassword(FirstHash, localTime);

        Assert.Equal(
            utcTime,
            account.PasswordCredential!.SetAt);

        Assert.Equal(
            TimeSpan.Zero,
            account.PasswordCredential.SetAt.Offset);
    }

    [Fact]
    public void SetInitialPassword_ShouldRejectDisabledAccount()
    {
        var account = CreateActiveOtpOnlyAccount();
        account.Disable();

        Assert.Throws<InvalidOperationException>(
            () => account.SetInitialPassword(
                FirstHash,
                account.CreatedAt.AddMinutes(1)));

        Assert.False(account.HasPassword);
        Assert.Equal(AccountStatus.Disabled, account.Status);
    }

    [Fact]
    public void SetInitialPassword_ShouldRejectExistingPassword()
    {
        var account = new UserAccount("ali@example.com");

        account.SetInitialPassword(
            FirstHash,
            account.CreatedAt);

        var original = account.PasswordCredential;

        Assert.Throws<InvalidOperationException>(
            () => account.SetInitialPassword(
                SecondHash,
                account.CreatedAt.AddMinutes(1)));

        Assert.Same(original, account.PasswordCredential);
        Assert.Equal(
            FirstHash,
            account.PasswordCredential!.EncodedHash);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SetInitialPassword_ShouldRejectBlankHash(
        string? hash)
    {
        var account = new UserAccount("ali@example.com");

        Assert.ThrowsAny<ArgumentException>(
            () => account.SetInitialPassword(
                hash!,
                account.CreatedAt));

        Assert.False(account.HasPassword);
        Assert.Null(account.PasswordCredential);
    }

    [Fact]
    public void SetInitialPassword_ShouldRejectDefaultTimestamp()
    {
        var account = new UserAccount("ali@example.com");

        Assert.Throws<ArgumentOutOfRangeException>(
            () => account.SetInitialPassword(
                FirstHash,
                default));

        Assert.Null(account.PasswordCredential);
    }

    [Fact]
    public void CanLoginWithPassword_ShouldRequireEmailVerification()
    {
        var account = new UserAccount("ali@example.com");

        account.SetInitialPassword(
            FirstHash,
            account.CreatedAt);

        Assert.False(account.CanLoginWithPassword);

        account.MarkEmailAsVerified();

        Assert.True(account.CanLoginWithPassword);
    }

    [Fact]
    public void CanLoginWithPassword_ShouldRejectOtpOnlyAccount()
    {
        var account = CreateActiveOtpOnlyAccount();

        Assert.Equal(AccountStatus.Active, account.Status);
        Assert.False(account.HasPassword);
        Assert.False(account.CanLoginWithPassword);
    }

    [Fact]
    public void Disable_ShouldPreserveCredentialAndBlockPasswordLogin()
    {
        var account = CreateActiveAccountWithPassword();
        var original = account.PasswordCredential;

        account.Disable();

        Assert.Equal(AccountStatus.Disabled, account.Status);
        Assert.Same(original, account.PasswordCredential);
        Assert.True(account.HasPassword);
        Assert.False(account.CanLoginWithPassword);
    }

    [Fact]
    public void Reactivate_ShouldPreservePasswordCredential()
    {
        var account = CreateActiveAccountWithPassword();
        var original = account.PasswordCredential;

        account.Disable();
        account.Reactivate();

        Assert.Equal(AccountStatus.Active, account.Status);
        Assert.Same(original, account.PasswordCredential);
        Assert.True(account.CanLoginWithPassword);
    }

    [Fact]
    public void ChangePassword_ShouldReplaceCurrentCredential()
    {
        var account = CreateActiveAccountWithPassword();
        var changedAt = account.CreatedAt.AddMinutes(10);

        var originalId = account.Id;
        var originalEmail = account.Email;
        var originalCreatedAt = account.CreatedAt;
        var originalVerifiedAt = account.EmailVerifiedAt;

        account.ChangePassword(SecondHash, changedAt);

        Assert.True(account.HasPassword);
        Assert.Equal(
            SecondHash,
            account.PasswordCredential!.EncodedHash);

        Assert.Equal(
            changedAt,
            account.PasswordCredential.SetAt);

        Assert.Equal(originalId, account.Id);
        Assert.Equal(originalEmail, account.Email);
        Assert.Equal(originalCreatedAt, account.CreatedAt);
        Assert.Equal(originalVerifiedAt, account.EmailVerifiedAt);
        Assert.Equal(AccountStatus.Active, account.Status);
    }

    [Fact]
    public void ChangePassword_ShouldNotMutateOldValueObject()
    {
        var account = CreateActiveAccountWithPassword();

        var original = account.PasswordCredential!;
        var originalSetAt = original.SetAt;

        account.ChangePassword(
            SecondHash,
            account.CreatedAt.AddMinutes(5));

        Assert.NotSame(original, account.PasswordCredential);

        Assert.Equal(FirstHash, original.EncodedHash);
        Assert.Equal(originalSetAt, original.SetAt);

        Assert.Equal(
            SecondHash,
            account.PasswordCredential!.EncodedHash);
    }

    [Fact]
    public void ChangePassword_ShouldRejectAccountWithoutPassword()
    {
        var account = CreateActiveOtpOnlyAccount();

        Assert.Throws<InvalidOperationException>(
            () => account.ChangePassword(
                SecondHash,
                account.CreatedAt.AddMinutes(5)));

        Assert.Null(account.PasswordCredential);
    }

    [Fact]
    public void ChangePassword_ShouldRejectPendingAccount()
    {
        var account = new UserAccount("ali@example.com");

        account.SetInitialPassword(
            FirstHash,
            account.CreatedAt);

        var original = account.PasswordCredential;

        Assert.Throws<InvalidOperationException>(
            () => account.ChangePassword(
                SecondHash,
                account.CreatedAt.AddMinutes(5)));

        Assert.Same(original, account.PasswordCredential);
        Assert.Equal(
            AccountStatus.PendingVerification,
            account.Status);
    }

    [Fact]
    public void ChangePassword_ShouldRejectDisabledAccount()
    {
        var account = CreateActiveAccountWithPassword();
        account.Disable();

        var original = account.PasswordCredential;

        Assert.Throws<InvalidOperationException>(
            () => account.ChangePassword(
                SecondHash,
                account.CreatedAt.AddMinutes(5)));

        Assert.Same(original, account.PasswordCredential);
        Assert.Equal(AccountStatus.Disabled, account.Status);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangePassword_ShouldRejectBlankHash(
        string? hash)
    {
        var account = CreateActiveAccountWithPassword();
        var original = account.PasswordCredential;

        Assert.ThrowsAny<ArgumentException>(
            () => account.ChangePassword(
                hash!,
                account.CreatedAt.AddMinutes(5)));

        Assert.Same(original, account.PasswordCredential);
    }

    [Fact]
    public void ChangePassword_ShouldRejectDefaultTimestamp()
    {
        var account = CreateActiveAccountWithPassword();
        var original = account.PasswordCredential;

        Assert.Throws<ArgumentOutOfRangeException>(
            () => account.ChangePassword(
                SecondHash,
                default));

        Assert.Same(original, account.PasswordCredential);
    }

    [Fact]
    public void ChangePassword_ShouldRejectOlderTimestamp()
    {
        var account = CreateActiveAccountWithPassword();
        var original = account.PasswordCredential;

        Assert.Throws<InvalidOperationException>(
            () => account.ChangePassword(
                SecondHash,
                account.CreatedAt.AddTicks(-1)));

        Assert.Same(original, account.PasswordCredential);
    }

    [Fact]
    public void ChangePassword_ShouldRejectSameEncodedHash()
    {
        var account = CreateActiveAccountWithPassword();
        var original = account.PasswordCredential;

        Assert.Throws<InvalidOperationException>(
            () => account.ChangePassword(
                FirstHash,
                account.CreatedAt.AddMinutes(5)));

        Assert.Same(original, account.PasswordCredential);
    }

    [Fact]
    public void ChangePassword_ShouldAllowDifferentHashAtSameTime()
    {
        var account = CreateActiveAccountWithPassword();
        var currentSetAt = account.PasswordCredential!.SetAt;

        account.ChangePassword(SecondHash, currentSetAt);

        Assert.Equal(
            SecondHash,
            account.PasswordCredential!.EncodedHash);

        Assert.Equal(
            currentSetAt,
            account.PasswordCredential.SetAt);
    }

    [Fact]
    public void ApplyVerifiedEmailChange_ShouldPreservePassword()
    {
        var account = CreateActiveAccountWithPassword();
        var original = account.PasswordCredential;

        var now = account.CreatedAt.AddMinutes(1);

        var requestId = account.RequestEmailChange(
            "new@example.com",
            now,
            TimeSpan.FromMinutes(15));

        account.ApplyVerifiedEmailChange(
            requestId,
            now.AddMinutes(2));

        Assert.Equal("new@example.com", account.Email);
        Assert.Same(original, account.PasswordCredential);
        Assert.True(account.CanLoginWithPassword);
    }

    private static UserAccount CreateActiveOtpOnlyAccount()
    {
        var account = new UserAccount("ali@example.com");

        account.MarkEmailAsVerified();

        return account;
    }

    private static UserAccount CreateActiveAccountWithPassword()
    {
        var account = new UserAccount("ali@example.com");

        account.SetInitialPassword(
            FirstHash,
            account.CreatedAt);

        account.MarkEmailAsVerified();

        return account;
    }
}


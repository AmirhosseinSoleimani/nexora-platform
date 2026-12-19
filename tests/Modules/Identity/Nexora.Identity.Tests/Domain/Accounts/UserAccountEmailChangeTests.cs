using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Tests.Domain.Accounts;

public sealed class UserAccountEmailChangeTests
{

    private static readonly DateTimeOffset Now = 
        new(2026, 12, 18, 8, 0, 0, TimeSpan.Zero);


    private static readonly TimeSpan Lifetime = 
        TimeSpan.FromMinutes(15);

    [Fact]
    public void RequestEmailChange_ShouldCreatePendingRequest()
    {
        var account = CreateActiveAccount();
        var oldVerifiedAt = account.EmailVerifiedAt;

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        var request = account.CurrentEmailChangeRequest;

        Assert.NotNull(request);
        Assert.Equal(id, request.Id);
        Assert.Equal("new@example.com", request.NewEmail);
        Assert.Equal(Now, request.RequestedAt);
        Assert.Equal(Now.Add(Lifetime), request.ExpiresAt);
        Assert.Equal(EmailChangeStatus.Pending, request.Status);

        Assert.Equal("test@example.com", account.Email);
        Assert.Equal(oldVerifiedAt, account.EmailVerifiedAt);
        Assert.Equal(AccountStatus.Active, account.Status);
    }

    [Fact]
    public void RequestEmailChange_ShouldTrimNewEmail()
    {
        var account = CreateActiveAccount();

        account.RequestEmailChange(
            "  new@example.com  ", Now, Lifetime);

        Assert.Equal(
            "new@example.com",
            account.CurrentEmailChangeRequest!.NewEmail);
    }

    [Fact]
    public void RequestEmailChange_ShouldReplacePreviousRequest()
    {
        var account = CreateActiveAccount();

        var oldId = account.RequestEmailChange(
            "first@example.com", Now, Lifetime);

        var oldRequest = account.CurrentEmailChangeRequest!;

        var newId = account.RequestEmailChange(
            "second@example.com", Now, Lifetime);

        Assert.NotEqual(oldId, newId);
        Assert.Equal(EmailChangeStatus.Cancelled, oldRequest.Status);
        Assert.Equal(newId, account.CurrentEmailChangeRequest!.Id);
        Assert.Equal(
            EmailChangeStatus.Pending,
            account.CurrentEmailChangeRequest.Status);
        Assert.Equal("second@example.com",
            account.CurrentEmailChangeRequest.NewEmail);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void RequestEmailChange_ShouldRejectBlankEmail(
        string? email)
    {
        var account = CreateActiveAccount();

        Assert.ThrowsAny<ArgumentException>(
            () => account.RequestEmailChange(
                email!, Now, Lifetime));

        Assert.Null(account.CurrentEmailChangeRequest);
    }

    [Theory]
    [InlineData("test@example.com")]
    [InlineData("TEST@example.com")]
    [InlineData("  test@example.com  ")]
    public void RequestEmailChange_ShouldRejectCurrentEmail(
        string email)
    {
        var account = CreateActiveAccount();

        Assert.Throws<InvalidOperationException>(
            () => account.RequestEmailChange(
                email, Now, Lifetime));

        Assert.Null(account.CurrentEmailChangeRequest);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void RequestEmailChange_ShouldRejectInvalidLifetime(
        int minutes)
    {
        var account = CreateActiveAccount();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => account.RequestEmailChange(
                "new@example.com",
                Now,
                TimeSpan.FromMinutes(minutes)));

        Assert.Null(account.CurrentEmailChangeRequest);
    }

    [Fact]
    public void RequestEmailChange_ShouldRejectPendingAccount()
    {
        var account = new UserAccount("test@example.com");

        Assert.Throws<InvalidOperationException>(
            () => account.RequestEmailChange(
                "new@example.com", Now, Lifetime));

        Assert.Equal(AccountStatus.PendingVerification, account.Status);
    }

    [Fact]
    public void RequestEmailChange_ShouldRejectDisabledAccount()
    {
        var account = CreateActiveAccount();
        account.Disable();

        Assert.Throws<InvalidOperationException>(
            () => account.RequestEmailChange(
                "new@example.com", Now, Lifetime));

        Assert.Equal(AccountStatus.Disabled, account.Status);
    }

    [Fact]
    public void InvalidRequest_ShouldPreserveExistingRequest()
    {
        var account = CreateActiveAccount();

        var id = account.RequestEmailChange(
            "first@example.com", Now, Lifetime);

        Assert.Throws<InvalidOperationException>(
            () => account.RequestEmailChange(
                "test@example.com", Now, Lifetime));

        Assert.Equal(id, account.CurrentEmailChangeRequest!.Id);
        Assert.Equal(
            EmailChangeStatus.Pending,
            account.CurrentEmailChangeRequest.Status);
    }

    [Fact]
    public void InvalidLifetime_ShouldPreserveExistingRequest()
    {
        var account = CreateActiveAccount();

        var id = account.RequestEmailChange(
            "first@example.com", Now, Lifetime);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => account.RequestEmailChange(
                "second@example.com", Now, TimeSpan.Zero));

        Assert.Equal(id, account.CurrentEmailChangeRequest!.Id);
        Assert.Equal(
            EmailChangeStatus.Pending,
            account.CurrentEmailChangeRequest.Status);
    }

    [Fact]
    public void CancelEmailChange_ShouldCancelCurrentRequest()
    {
        var account = CreateActiveAccount();
        var verifiedAt = account.EmailVerifiedAt;

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        var request = account.CurrentEmailChangeRequest!;

        account.CancelEmailChange(id);

        Assert.Equal(EmailChangeStatus.Cancelled, request.Status);
        Assert.Null(account.CurrentEmailChangeRequest);
        Assert.Equal("test@example.com", account.Email);
        Assert.Equal(verifiedAt, account.EmailVerifiedAt);
        Assert.Equal(AccountStatus.Active, account.Status);
    }

    [Fact]
    public void CancelEmailChange_ShouldRejectWrongRequestId()
    {
        var account = CreateActiveAccount();

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        Assert.Throws<InvalidOperationException>(
            () => account.CancelEmailChange(Guid.NewGuid()));

        Assert.Equal(id, account.CurrentEmailChangeRequest!.Id);
        Assert.Equal(
            EmailChangeStatus.Pending,
            account.CurrentEmailChangeRequest.Status);
    }

    [Fact]
    public void CancelEmailChange_ShouldRejectMissingRequest()
    {
        var account = CreateActiveAccount();

        Assert.Throws<InvalidOperationException>(
            () => account.CancelEmailChange(Guid.NewGuid()));
    }

    [Fact]
    public void CancelEmailChange_ShouldRejectRepeatedCancellation()
    {
        var account = CreateActiveAccount();

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        account.CancelEmailChange(id);

        Assert.Throws<InvalidOperationException>(
            () => account.CancelEmailChange(id));
    }

    [Fact]
    public void ApplyVerifiedEmailChange_ShouldUpdateEmail()
    {
        var account = CreateActiveAccount();
        var oldVerifiedAt = account.EmailVerifiedAt;

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        var request = account.CurrentEmailChangeRequest!;
        var confirmedAt = Now.AddMinutes(5);

        // Application must verify the OTP before this call.
        account.ApplyVerifiedEmailChange(id, confirmedAt);

        Assert.Equal("new@example.com", account.Email);
        Assert.Equal(confirmedAt, account.EmailVerifiedAt);
        Assert.NotEqual(oldVerifiedAt, account.EmailVerifiedAt);
        Assert.Equal(AccountStatus.Active, account.Status);
        Assert.Equal(EmailChangeStatus.Confirmed, request.Status);
        Assert.Null(account.CurrentEmailChangeRequest);
    }

    [Fact]
    public void ApplyVerifiedEmailChange_ShouldRejectWrongRequestId()
    {
        var account = CreateActiveAccount();

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        Assert.Throws<InvalidOperationException>(
            () => account.ApplyVerifiedEmailChange(
                Guid.NewGuid(), Now.AddMinutes(5)));

        Assert.Equal("test@example.com", account.Email);
        Assert.Equal(id, account.CurrentEmailChangeRequest!.Id);
    }

    [Fact]
    public void ApplyVerifiedEmailChange_ShouldRejectMissingRequest()
    {
        var account = CreateActiveAccount();

        Assert.Throws<InvalidOperationException>(
            () => account.ApplyVerifiedEmailChange(
                Guid.NewGuid(), Now.AddMinutes(5)));
    }

    [Fact]
    public void ApplyVerifiedEmailChange_ShouldRejectReplacedRequest()
    {
        var account = CreateActiveAccount();

        var oldId = account.RequestEmailChange(
            "first@example.com", Now, Lifetime);

        var newId = account.RequestEmailChange(
            "second@example.com", Now, Lifetime);

        Assert.Throws<InvalidOperationException>(
            () => account.ApplyVerifiedEmailChange(
                oldId, Now.AddMinutes(5)));

        Assert.Equal("test@example.com", account.Email);
        Assert.Equal(newId, account.CurrentEmailChangeRequest!.Id);
    }

    [Theory]
    [InlineData(15)]
    [InlineData(16)]
    public void ApplyVerifiedEmailChange_ShouldRejectExpiredRequest(
        int minutes)
    {
        var account = CreateActiveAccount();

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        var originalVerifiedAt = account.EmailVerifiedAt;

        Assert.Throws<InvalidOperationException>(
            () => account.ApplyVerifiedEmailChange(
                id, Now.AddMinutes(minutes)));

        Assert.Equal("test@example.com", account.Email);
        Assert.Equal(originalVerifiedAt, account.EmailVerifiedAt);
        Assert.Equal(
            EmailChangeStatus.Pending,
            account.CurrentEmailChangeRequest!.Status);
    }

    [Fact]
    public void ApplyVerifiedEmailChange_ShouldRejectTimeBeforeRequest()
    {
        var account = CreateActiveAccount();

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        Assert.Throws<InvalidOperationException>(
            () => account.ApplyVerifiedEmailChange(
                id, Now.AddSeconds(-1)));

        Assert.Equal("test@example.com", account.Email);
        Assert.NotNull(account.CurrentEmailChangeRequest);
    }

    [Fact]
    public void ApplyVerifiedEmailChange_ShouldRejectDisabledAccount()
    {
        var account = CreateActiveAccount();

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        account.Disable();

        Assert.Throws<InvalidOperationException>(
            () => account.ApplyVerifiedEmailChange(
                id, Now.AddMinutes(5)));

        Assert.Equal("test@example.com", account.Email);
        Assert.Equal(AccountStatus.Disabled, account.Status);
    }

    [Fact]
    public void ApplyVerifiedEmailChange_ShouldRejectReplay()
    {
        var account = CreateActiveAccount();

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        account.ApplyVerifiedEmailChange(id, Now.AddMinutes(1));

        Assert.Throws<InvalidOperationException>(
            () => account.ApplyVerifiedEmailChange(
                id, Now.AddMinutes(2)));

        Assert.Equal("new@example.com", account.Email);
    }

    [Fact]
    public void Disable_ShouldCancelPendingEmailChange()
    {
        var account = CreateActiveAccount();

        account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        var request = account.CurrentEmailChangeRequest!;

        account.Disable();

        Assert.Equal(EmailChangeStatus.Cancelled, request.Status);
        Assert.Null(account.CurrentEmailChangeRequest);
        Assert.Equal("test@example.com", account.Email);
    }

    [Fact]
    public void Reactivate_ShouldNotRestoreCancelledEmailChange()
    {
        var account = CreateActiveAccount();

        account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        account.Disable();
        account.Reactivate();

        Assert.Equal(AccountStatus.Active, account.Status);
        Assert.Null(account.CurrentEmailChangeRequest);
        Assert.Equal("test@example.com", account.Email);
    }

    [Fact]
    public void CancelEmailChange_ShouldPreventConfirmation()
    {
        var account = CreateActiveAccount();

        var id = account.RequestEmailChange(
            "new@example.com", Now, Lifetime);

        account.CancelEmailChange(id);

        Assert.Throws<InvalidOperationException>(
            () => account.ApplyVerifiedEmailChange(
                id, Now.AddMinutes(1)));

        Assert.Equal("test@example.com", account.Email);
    }

    private static UserAccount CreateActiveAccount()
    {
        var account = new UserAccount("test@example.com");
        account.MarkEmailAsVerified();
        return account;
    }
}

using Nexora.Identity.Domain.Sessions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Tests.Domain.Sessions;

public sealed class AuthenticationSessionTests
{
    private static readonly Guid UserAccountId =
        Guid.Parse("96e7ac1c-4c48-450e-a3bb-79be93456e81");

    private static readonly DateTimeOffset Now =
        new(2026, 12, 18, 12, 0, 0, TimeSpan.Zero);

    private static readonly TimeSpan Lifetime =
        TimeSpan.FromMinutes(30);

    [Fact]
    public void Constructor_ShouldInitializeSession()
    {
        var session = CreateSession();

        Assert.NotEqual(Guid.Empty, session.Id);
        Assert.Equal(UserAccountId, session.UserAccountId);
        Assert.Equal(Now, session.CreatedAt);
        Assert.Equal(Now.Add(Lifetime), session.ExpiresAt);
        Assert.Null(session.RevokedAt);
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        var first = CreateSession();
        var second = CreateSession();

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyUserAccountId()
    {
        Assert.Throws<ArgumentException>(
            () => new AuthenticationSession(
                Guid.Empty, Now, Lifetime));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_ShouldRejectNonPositiveLifetime(
        int minutes)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new AuthenticationSession(
                UserAccountId,
                Now,
                TimeSpan.FromMinutes(minutes)));
    }

    [Fact]
    public void Constructor_ShouldNormalizeCreatedAtToUtc()
    {
        var localTime = new DateTimeOffset(
            2026, 12, 18, 15, 30, 0,
            TimeSpan.FromHours(3.5));

        var session = new AuthenticationSession(
            UserAccountId, localTime, Lifetime);

        Assert.Equal(Now, session.CreatedAt);
        Assert.Equal(TimeSpan.Zero, session.CreatedAt.Offset);
        Assert.Equal(Now.Add(Lifetime), session.ExpiresAt);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(1799, true)]
    [InlineData(1800, false)]
    [InlineData(1801, false)]
    public void IsActiveAt_ShouldRespectTimeWindow(
        int seconds,
        bool expected)
    {
        var session = CreateSession();

        var result = session.IsActiveAt(
            Now.AddSeconds(seconds));

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Revoke_ShouldSucceedForActiveSession()
    {
        var session = CreateSession();
        var revokedAt = Now.AddMinutes(10);

        var result = session.Revoke(revokedAt);

        Assert.True(result);
        Assert.Equal(revokedAt, session.RevokedAt);
        Assert.False(session.IsActiveAt(revokedAt));
    }

    [Fact]
    public void Revoke_ShouldSucceedAtCreationTime()
    {
        var session = CreateSession();

        var result = session.Revoke(Now);

        Assert.True(result);
        Assert.Equal(Now, session.RevokedAt);
    }

    [Fact]
    public void Revoke_ShouldSucceedJustBeforeExpiration()
    {
        var session = CreateSession();
        var time = session.ExpiresAt.AddTicks(-1);

        var result = session.Revoke(time);

        Assert.True(result);
        Assert.Equal(time, session.RevokedAt);
    }

    [Theory]
    [InlineData(1800)]
    [InlineData(1801)]
    public void Revoke_ShouldNotRevokeExpiredSession(
        int seconds)
    {
        var session = CreateSession();

        var result = session.Revoke(
            Now.AddSeconds(seconds));

        Assert.False(result);
        Assert.Null(session.RevokedAt);
    }

    [Fact]
    public void Revoke_ShouldReturnFalseWhenAlreadyRevoked()
    {
        var session = CreateSession();

        var firstRevocation = Now.AddMinutes(5);
        var secondRevocation = Now.AddMinutes(10);

        Assert.True(session.Revoke(firstRevocation));

        var result = session.Revoke(secondRevocation);

        Assert.False(result);
        Assert.Equal(firstRevocation, session.RevokedAt);
    }

    [Fact]
    public void Revoke_ShouldRejectTimeBeforeCreation()
    {
        var session = CreateSession();

        Assert.Throws<InvalidOperationException>(
            () => session.Revoke(Now.AddSeconds(-1)));

        Assert.Null(session.RevokedAt);
        Assert.True(session.IsActiveAt(Now));
    }

    [Fact]
    public void Revoke_ShouldNormalizeRevokedAtToUtc()
    {
        var session = CreateSession();

        var localTime = new DateTimeOffset(
            2026, 12, 18, 15, 40, 0,
            TimeSpan.FromHours(3.5));

        var result = session.Revoke(localTime);

        Assert.True(result);
        Assert.Equal(Now.AddMinutes(10), session.RevokedAt);
        Assert.Equal(
            TimeSpan.Zero,
            session.RevokedAt!.Value.Offset);
    }

    [Fact]
    public void IsActiveAt_ShouldReturnFalseAfterRevocation()
    {
        var session = CreateSession();

        session.Revoke(Now.AddMinutes(5));

        Assert.False(
            session.IsActiveAt(Now.AddMinutes(6)));

        Assert.False(
            session.IsActiveAt(Now.AddMinutes(20)));

        Assert.False(
            session.IsActiveAt(session.ExpiresAt));
    }

    [Fact]
    public void Revoke_ShouldNotModifyExpiration()
    {
        var session = CreateSession();

        var originalCreatedAt = session.CreatedAt;
        var originalExpiresAt = session.ExpiresAt;

        session.Revoke(Now.AddMinutes(5));

        Assert.Equal(originalCreatedAt, session.CreatedAt);
        Assert.Equal(originalExpiresAt, session.ExpiresAt);
        Assert.Equal(UserAccountId, session.UserAccountId);
    }

    private static AuthenticationSession CreateSession()
    {
        return new AuthenticationSession(
            UserAccountId,
            Now,
            Lifetime);
    }
}

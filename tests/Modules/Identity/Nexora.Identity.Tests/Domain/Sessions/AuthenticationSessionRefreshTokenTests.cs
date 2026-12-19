using Nexora.Identity.Domain.Sessions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Tests.Domain.Sessions;

public sealed class AuthenticationSessionRefreshTokenTests
{
    private static readonly Guid UserId =
        Guid.Parse("96e7ac1c-4c48-450e-a3bb-79be93456e81");

    private static readonly DateTimeOffset Now =
        new(2026, 12, 18, 12, 0, 0, TimeSpan.Zero);

    private static readonly TimeSpan SessionLifetime =
        TimeSpan.FromMinutes(30);

    private static readonly TimeSpan TokenLifetime =
        TimeSpan.FromMinutes(10);

    private static readonly string HashA = new('a', 64);
    private static readonly string HashB = new('b', 64);
    private static readonly string HashC = new('c', 64);
    private static readonly string HashD = new('d', 64);

    [Fact]
    public void IssueInitial_ShouldCreateFirstRefreshToken()
    {
        var session = CreateSession();

        var id = session.IssueInitialRefreshToken(
            HashA, Now, TokenLifetime);

        var token = Assert.Single(session.RefreshTokens);

        Assert.Equal(id, token.Id);
        Assert.Equal(HashA, token.TokenHash);
        Assert.Equal(Now, token.IssuedAt);
        Assert.Equal(Now.Add(TokenLifetime), token.ExpiresAt);
        Assert.Null(token.ConsumedAt);
        Assert.True(session.IsActiveAt(Now));
    }

    [Fact]
    public void IssueInitial_ShouldNotExceedSessionExpiration()
    {
        var session = CreateSession();

        session.IssueInitialRefreshToken(
            HashA, Now, TimeSpan.FromHours(1));

        var token = Assert.Single(session.RefreshTokens);

        Assert.Equal(session.ExpiresAt, token.ExpiresAt);
    }

    [Fact]
    public void IssueInitial_ShouldRejectDuplicateIssuance()
    {
        var session = CreateSession();

        session.IssueInitialRefreshToken(
            HashA, Now, TokenLifetime);

        Assert.Throws<InvalidOperationException>(
            () => session.IssueInitialRefreshToken(
                HashB, Now, TokenLifetime));

        Assert.Single(session.RefreshTokens);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-a-hash")]
    public void IssueInitial_ShouldRejectMalformedHash(
        string? hash)
    {
        var session = CreateSession();

        Assert.Throws<ArgumentException>(
            () => session.IssueInitialRefreshToken(
                hash!, Now, TokenLifetime));

        Assert.Empty(session.RefreshTokens);
    }

    [Fact]
    public void IssueInitial_ShouldRejectUppercaseHash()
    {
        var session = CreateSession();

        Assert.Throws<ArgumentException>(
            () => session.IssueInitialRefreshToken(
                new string('A', 64),
                Now,
                TokenLifetime));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void IssueInitial_ShouldRejectInvalidLifetime(
        int minutes)
    {
        var session = CreateSession();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => session.IssueInitialRefreshToken(
                HashA,
                Now,
                TimeSpan.FromMinutes(minutes)));

        Assert.Empty(session.RefreshTokens);
    }

    [Fact]
    public void IssueInitial_ShouldRejectExpiredSession()
    {
        var session = CreateSession();

        Assert.Throws<InvalidOperationException>(
            () => session.IssueInitialRefreshToken(
                HashA,
                session.ExpiresAt,
                TokenLifetime));
    }

    [Fact]
    public void IssueInitial_ShouldRejectRevokedSession()
    {
        var session = CreateSession();
        session.Revoke(Now.AddMinutes(1));

        Assert.Throws<InvalidOperationException>(
            () => session.IssueInitialRefreshToken(
                HashA,
                Now.AddMinutes(2),
                TokenLifetime));
    }

    [Fact]
    public void IssueInitial_ShouldRejectTimeBeforeCreation()
    {
        var session = CreateSession();

        Assert.Throws<InvalidOperationException>(
            () => session.IssueInitialRefreshToken(
                HashA,
                Now.AddTicks(-1),
                TokenLifetime));
    }

    [Fact]
    public void Rotate_ShouldConsumeOldAndIssueNewToken()
    {
        var session = CreateSessionWithToken();
        var oldToken = Assert.Single(session.RefreshTokens);

        var rotationTime = Now.AddMinutes(2);

        var result = session.RotateRefreshToken(
            HashA, HashB, rotationTime, TokenLifetime);

        Assert.Equal(
            RefreshTokenRotationResult.Rotated, result);

        Assert.Equal(2, session.RefreshTokens.Count);
        Assert.Equal(rotationTime, oldToken.ConsumedAt);

        var newToken = session.RefreshTokens.Single(
            x => x.TokenHash == HashB);

        Assert.Null(newToken.ConsumedAt);
        Assert.Equal(rotationTime, newToken.IssuedAt);
        Assert.Equal(
            rotationTime.Add(TokenLifetime),
            newToken.ExpiresAt);

        Assert.Null(session.RevokedAt);
    }

    [Fact]
    public void Rotate_ShouldSupportMultipleRotations()
    {
        var session = CreateSessionWithToken();

        var first = session.RotateRefreshToken(
            HashA, HashB,
            Now.AddMinutes(2), TokenLifetime);

        var second = session.RotateRefreshToken(
            HashB, HashC,
            Now.AddMinutes(4), TokenLifetime);

        Assert.Equal(RefreshTokenRotationResult.Rotated, first);

        Assert.Equal( RefreshTokenRotationResult.Rotated, second);

        Assert.Equal(3, session.RefreshTokens.Count);
        Assert.Equal(
            2,
            session.RefreshTokens.Count(
                x => x.ConsumedAt is not null));

        var current = Assert.Single(
            session.RefreshTokens,
                x => x.ConsumedAt is null);

        Assert.Equal(HashC, current.TokenHash);
    }

    [Fact]
    public void Rotate_ShouldRejectUnknownTokenWithoutRevoking()
    {
        var session = CreateSessionWithToken();

        var result = session.RotateRefreshToken(
            HashD, HashB,
            Now.AddMinutes(2), TokenLifetime);

        Assert.Equal(
            RefreshTokenRotationResult.InvalidToken, result);

        Assert.Null(session.RevokedAt);
        Assert.Single(session.RefreshTokens);
        Assert.Null(session.RefreshTokens.Single().ConsumedAt);
    }

    [Fact]
    public void Rotate_ShouldRejectWhenNoTokenWasIssued()
    {
        var session = CreateSession();

        var result = session.RotateRefreshToken(
            HashA, HashB, Now, TokenLifetime);

        Assert.Equal(
            RefreshTokenRotationResult.InvalidToken, result);

        Assert.Empty(session.RefreshTokens);
        Assert.Null(session.RevokedAt);
    }

    [Fact]
    public void Rotate_ShouldRejectNotYetIssuedToken()
    {
        var session = CreateSession();

        session.IssueInitialRefreshToken(
            HashA,
            Now.AddMinutes(5),
            TokenLifetime);

        var result = session.RotateRefreshToken(
            HashA, HashB,
            Now.AddMinutes(4),
            TokenLifetime);

        Assert.Equal(
            RefreshTokenRotationResult.InvalidToken, result);

        Assert.Single(session.RefreshTokens);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    public void Rotate_ShouldRejectExpiredToken(
        int minutes)
    {
        var session = CreateSessionWithToken();

        var result = session.RotateRefreshToken(
            HashA, HashB,
            Now.AddMinutes(minutes),
            TokenLifetime);

        Assert.Equal(
            RefreshTokenRotationResult.ExpiredToken, result);

        Assert.Null(session.RevokedAt);
        Assert.Single(session.RefreshTokens);
        Assert.Null(session.RefreshTokens.Single().ConsumedAt);
    }

    [Fact]
    public void Rotate_ShouldRejectExpiredSession()
    {
        var session = CreateSessionWithToken();

        var result = session.RotateRefreshToken(
            HashA, HashB,
            session.ExpiresAt,
            TokenLifetime);

        Assert.Equal(
            RefreshTokenRotationResult.SessionInactive, result);

        Assert.Single(session.RefreshTokens);
    }

    [Fact]
    public void Rotate_ShouldRejectRevokedSession()
    {
        var session = CreateSessionWithToken();

        session.Revoke(Now.AddMinutes(1));

        var result = session.RotateRefreshToken(
            HashA, HashB,
            Now.AddMinutes(2),
            TokenLifetime);

        Assert.Equal(
            RefreshTokenRotationResult.SessionInactive, result);

        Assert.Single(session.RefreshTokens);
    }

    [Fact]
    public void Rotate_ShouldDetectReplayAndRevokeSession()
    {
        var session = CreateSessionWithToken();

        session.RotateRefreshToken(
            HashA, HashB,
            Now.AddMinutes(2),
            TokenLifetime);

        var replayTime = Now.AddMinutes(3);

        var result = session.RotateRefreshToken(
            HashA, HashC,
            replayTime,
            TokenLifetime);

        Assert.Equal(
            RefreshTokenRotationResult.ReplayDetected, result);

        Assert.Equal(replayTime, session.RevokedAt);
        Assert.False(session.IsActiveAt(replayTime));
        Assert.Equal(2, session.RefreshTokens.Count);
    }

    [Fact]
    public void Rotate_ShouldDetectReplayOfOlderToken()
    {
        var session = CreateSessionWithToken();

        session.RotateRefreshToken(
            HashA, HashB,
            Now.AddMinutes(2), TokenLifetime);

        session.RotateRefreshToken(
            HashB, HashC,
            Now.AddMinutes(4), TokenLifetime);

        var result = session.RotateRefreshToken(
            HashA, HashD,
            Now.AddMinutes(5), TokenLifetime);

        Assert.Equal(
            RefreshTokenRotationResult.ReplayDetected, result);

        Assert.Equal(
            Now.AddMinutes(5), session.RevokedAt);

        Assert.Equal(3, session.RefreshTokens.Count);
    }

    [Fact]
    public void Rotate_ShouldRejectSameHashWithoutMutation()
    {
        var session = CreateSessionWithToken();

        Assert.Throws<InvalidOperationException>(
            () => session.RotateRefreshToken(
                HashA, HashA,
                Now.AddMinutes(2), TokenLifetime));

        Assert.Single(session.RefreshTokens);
        Assert.Null(session.RefreshTokens.Single().ConsumedAt);
        Assert.Null(session.RevokedAt);
    }

    [Fact]
    public void Rotate_ShouldRejectReusingHistoricalHash()
    {
        var session = CreateSessionWithToken();

        session.RotateRefreshToken(
            HashA, HashB,
            Now.AddMinutes(2), TokenLifetime);

        Assert.Throws<InvalidOperationException>(
            () => session.RotateRefreshToken(
                HashB, HashA,
                Now.AddMinutes(3), TokenLifetime));

        Assert.Equal(2, session.RefreshTokens.Count);

        var current = session.RefreshTokens.Single(
            x => x.TokenHash == HashB);

        Assert.Null(current.ConsumedAt);
        Assert.Null(session.RevokedAt);
    }

    [Fact]
    public void Rotate_ShouldRejectMalformedNewHashWithoutMutation()
    {
        var session = CreateSessionWithToken();

        Assert.Throws<ArgumentException>(
            () => session.RotateRefreshToken(
                HashA, "invalid",
                Now.AddMinutes(2), TokenLifetime));

        Assert.Single(session.RefreshTokens);
        Assert.Null(session.RefreshTokens.Single().ConsumedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Rotate_ShouldRejectInvalidLifetimeWithoutMutation(
        int minutes)
    {
        var session = CreateSessionWithToken();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => session.RotateRefreshToken(
                HashA, HashB,
                Now.AddMinutes(2),
                TimeSpan.FromMinutes(minutes)));

        Assert.Single(session.RefreshTokens);
        Assert.Null(session.RefreshTokens.Single().ConsumedAt);
    }

    [Fact]
    public void Rotate_ShouldCapExpirationAtSessionExpiration()
    {
        var session = CreateSessionWithToken();

        var result = session.RotateRefreshToken(
            HashA, HashB,
            Now.AddMinutes(9),
            TimeSpan.FromHours(1));

        Assert.Equal(
            RefreshTokenRotationResult.Rotated, result);

        var newToken = session.RefreshTokens.Single(
            x => x.TokenHash == HashB);

        Assert.Equal(session.ExpiresAt, newToken.ExpiresAt);
    }

    [Fact]
    public void Rotate_ShouldNormalizeTimestampsToUtc()
    {
        var session = CreateSessionWithToken();

        var localTime = new DateTimeOffset(
            2026, 12, 18, 15, 32, 0,
            TimeSpan.FromHours(3.5));

        var result = session.RotateRefreshToken(
            HashA, HashB,
            localTime,
            TokenLifetime);

        Assert.Equal(
            RefreshTokenRotationResult.Rotated, result);

        var oldToken = session.RefreshTokens.Single(
            x => x.TokenHash == HashA);

        var newToken = session.RefreshTokens.Single(
            x => x.TokenHash == HashB);

        Assert.Equal(
            TimeSpan.Zero,
            oldToken.ConsumedAt!.Value.Offset);

        Assert.Equal(
            TimeSpan.Zero,
            newToken.IssuedAt.Offset);

        Assert.Equal(
            Now.AddMinutes(2),
            newToken.IssuedAt);
    }

    private static AuthenticationSession CreateSession()
    {
        return new AuthenticationSession(
            UserId,
            Now,
            SessionLifetime);
    }

    private static AuthenticationSession CreateSessionWithToken()
    {
        var session = CreateSession();

        session.IssueInitialRefreshToken(HashA, Now, TokenLifetime);

        return session;
    }
}
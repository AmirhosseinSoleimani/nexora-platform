using Nexora.Identity.Domain.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Tests.Domain.Accounts;

public sealed class PasswordCredentialTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Constructor_ShouldStoreEncodedHashAndSetTime()
    {
        var credential = new PasswordCredential(
            "encoded-hash-1",
            Now);

        Assert.Equal("encoded-hash-1", credential.EncodedHash);
        Assert.Equal(Now, credential.SetAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldRejectBlankHash(string? hash)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new PasswordCredential(hash!, Now));
    }

    [Fact]
    public void Constructor_ShouldRejectDefaultTimestamp()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new PasswordCredential(
                "encoded-hash-1",
                default));
    }

    [Fact]
    public void Constructor_ShouldNormalizeTimestampToUtc()
    {
        var localTime = new DateTimeOffset(
            2026, 12, 19, 15, 30, 0,
            TimeSpan.FromHours(3.5));

        var credential = new PasswordCredential(
            "encoded-hash-1",
            localTime);

        Assert.Equal(Now, credential.SetAt);
        Assert.Equal(TimeSpan.Zero, credential.SetAt.Offset);
    }

    [Fact]
    public void ValueObjects_WithSameValues_ShouldBeEqual()
    {
        var first = new PasswordCredential(
            "encoded-hash-1",
            Now);

        var second = new PasswordCredential(
            "encoded-hash-1",
            Now);

        Assert.NotSame(first, second);
        Assert.Equal(first, second);
    }

    [Fact]
    public void ValueObjects_WithDifferentHashes_ShouldNotBeEqual()
    {
        var first = new PasswordCredential(
            "encoded-hash-1",
            Now);

        var second = new PasswordCredential(
            "encoded-hash-2",
            Now);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void ValueObjects_WithDifferentTimes_ShouldNotBeEqual()
    {
        var first = new PasswordCredential(
            "encoded-hash-1",
            Now);

        var second = new PasswordCredential(
            "encoded-hash-1",
            Now.AddMinutes(1));

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void ToString_ShouldNotExposeEncodedHash()
    {
        const string secretHash = "sensitive-encoded-hash";

        var credential = new PasswordCredential(
            secretHash,
            Now);

        var text = credential.ToString();

        Assert.DoesNotContain(secretHash, text);
        Assert.Equal("PasswordCredential [REDACTED]", text);
    }
}

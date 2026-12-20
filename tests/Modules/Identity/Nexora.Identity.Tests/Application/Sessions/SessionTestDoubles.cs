using System.Security.Cryptography;
using System.Text;
using Nexora.Identity.Application.Accounts.Contracts;
using Nexora.Identity.Application.Common.Configuration;
using Nexora.Identity.Application.Common.Persistence;
using Nexora.Identity.Application.Common.Security;
using Nexora.Identity.Application.Sessions.Contracts;
using Nexora.Identity.Application.Sessions.Create;
using Nexora.Identity.Application.Sessions.Refresh;
using Nexora.Identity.Application.Sessions.SecurityEvents;
using Nexora.Identity.Domain.Accounts;
using Nexora.Identity.Domain.Sessions;

namespace Nexora.Identity.Tests.Application.Sessions;

internal sealed class SessionTestFixture
{
    public static readonly DateTimeOffset Start =
        new(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);

    public FrozenClock Clock { get; } = new(Start);

    public FakeAccounts Accounts { get; } = new();

    public FakeSessions Sessions { get; } = new();

    public FakeUnitOfWork UnitOfWork { get; } = new();

    public FakeSecurityEvents SecurityEvents { get; } = new();

    public FakeRefreshTokenGenerator TokenGenerator { get; } = new();

    public Sha256Hasher Hasher { get; } = new();

    public FakeAccessTokenGenerator AccessTokens { get; } = new();

    public FakeActor Actor { get; } = new();

    public IdentitySessionPolicy Policy { get; } = new(
        TimeSpan.FromHours(2),
        TimeSpan.FromMinutes(30));

    public UserAccount AddActiveAccount()
    {
        var account = new UserAccount(
            $"{Guid.NewGuid():N}@example.com");

        account.MarkEmailAsVerified();
        Accounts.Add(account);

        return account;
    }

    public AuthenticationSession AddSession(
        Guid ownerId,
        string? initialRawToken = null,
        DateTimeOffset? createdAt = null,
        TimeSpan? lifetime = null)
    {
        var created = createdAt ?? Start;

        var session = new AuthenticationSession(
            ownerId,
            created,
            lifetime ?? TimeSpan.FromHours(2));

        if (initialRawToken is not null)
        {
            session.IssueInitialRefreshToken(
                Hasher.ComputeHash(initialRawToken),
                created,
                TimeSpan.FromMinutes(30));
        }

        Sessions.Stored.Add(session);

        return session;
    }

    public CreateAuthenticationSessionHandler CreateHandler() => new(
        Accounts,
        Sessions,
        UnitOfWork,
        TokenGenerator,
        Hasher,
        AccessTokens,
        Policy,
        Clock);

    public RefreshSessionHandler RefreshHandler() => new(
        Accounts,
        Sessions,
        UnitOfWork,
        SecurityEvents,
        TokenGenerator,
        Hasher,
        AccessTokens,
        Policy,
        Clock);
}

internal sealed class FrozenClock(
    DateTimeOffset utcNow) : TimeProvider
{
    public DateTimeOffset Current { get; set; } = utcNow;

    public override DateTimeOffset GetUtcNow() => Current;
}

internal sealed class FakeAccounts : IUserAccountRepository
{
    private readonly Dictionary<Guid, UserAccount> _accounts = [];

    public void Add(UserAccount account)
    {
        _accounts.Add(account.Id, account);
    }

    public Task<UserAccount?> GetByIdAsync(
        Guid userAccountId,
        CancellationToken cancellationToken)
    {
        _accounts.TryGetValue(userAccountId, out var account);

        return Task.FromResult(account);
    }

    public Task<UserAccount?> FindByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var account = _accounts.Values.SingleOrDefault(
            x => string.Equals(
                x.Email,
                email,
                StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(account);
    }

    public Task AddAsync(
        UserAccount account,
        CancellationToken cancellationToken)
    {
        Add(account);
        return Task.CompletedTask;
    }
}

internal sealed class FakeSessions : IAuthenticationSessionRepository
{
    public List<AuthenticationSession> Stored { get; } = [];

    public Task<AuthenticationSession?> GetByIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Stored.SingleOrDefault(x => x.Id == sessionId));
    }

    public Task<AuthenticationSession?> FindByRefreshTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Stored.SingleOrDefault(
                x => x.RefreshTokens.Any(
                    t => t.TokenHash == tokenHash)));
    }

    public Task<IReadOnlyList<AuthenticationSession>>
        GetActiveByAccountIdAsync(
            Guid userAccountId,
            DateTimeOffset now,
            CancellationToken cancellationToken)
    {
        IReadOnlyList<AuthenticationSession> result =
            Stored.Where(x =>
                    x.UserAccountId == userAccountId &&
                    x.IsActiveAt(now))
                .ToArray();

        return Task.FromResult(result);
    }

    public Task AddAsync(
        AuthenticationSession session,
        CancellationToken cancellationToken)
    {
        Stored.Add(session);
        return Task.CompletedTask;
    }
}

internal sealed class FakeUnitOfWork : IIdentityUnitOfWork
{
    public int SaveCalls { get; private set; }

    public bool ThrowOnSave { get; set; }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        if (ThrowOnSave)
        {
            throw new InvalidOperationException(
                "Simulated database failure.");
        }

        SaveCalls++;

        return Task.FromResult(1);
    }
}

internal sealed class FakeSecurityEvents
    : ISessionSecurityEventRepository
{
    public List<SessionSecurityEvent> Events { get; } = [];

    public Task AddAsync(
        SessionSecurityEvent securityEvent,
        CancellationToken cancellationToken)
    {
        Events.Add(securityEvent);
        return Task.CompletedTask;
    }
}

internal sealed class FakeRefreshTokenGenerator
    : IRefreshTokenGenerator
{
    public Queue<string> Values { get; } = new();

    public int CallCount { get; private set; }

    public string Generate()
    {
        CallCount++;

        return Values.Dequeue();
    }
}

internal sealed class Sha256Hasher : IRefreshTokenHasher
{
    public string ComputeHash(string rawToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rawToken);

        var data = SHA256.HashData(
            Encoding.UTF8.GetBytes(rawToken));

        return Convert.ToHexString(data).ToLowerInvariant();
    }
}

internal sealed class FakeAccessTokenGenerator
    : IAccessTokenGenerator
{
    public bool ThrowOnGenerate { get; set; }

    public DateTimeOffset? OverrideExpiration { get; set; }

    public int CallCount { get; private set; }

    public IssuedAccessToken Generate(
        Guid userAccountId,
        Guid sessionId,
        DateTimeOffset issuedAt,
        DateTimeOffset sessionExpiresAt)
    {
        CallCount++;

        if (ThrowOnGenerate)
        {
            throw new InvalidOperationException(
                "Simulated token signing failure.");
        }

        var expiration =
            OverrideExpiration ?? issuedAt.AddMinutes(5);

        if (expiration > sessionExpiresAt &&
            OverrideExpiration is null)
        {
            expiration = sessionExpiresAt;
        }

        return new IssuedAccessToken(
            $"access-{sessionId}",
            expiration);
    }
}

internal sealed class FakeActor
    : IAuthenticatedSessionContext
{
    public Guid UserAccountId { get; set; }

    public Guid SessionId { get; set; }
}
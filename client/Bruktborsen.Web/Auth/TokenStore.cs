using System.Collections.Concurrent;
using System.Net.Http.Json;

namespace Bruktborsen.Web.Auth;

// Svaret fra API-ets /api/auth/login og /api/auth/refresh
public sealed record TokenResponse(string AccessToken, int ExpiresIn, string RefreshToken);

// Holder tokenene fra API-et på serveren, én oppføring per innlogget økt.
// Nettleseren får bare en cookie med økt-id-en, aldri selve tokenet.
// Lageret ligger i minnet. Etter en omstart er øktene borte, og brukerne må logge inn på nytt.
public sealed class TokenStore(IHttpClientFactory httpFactory, TimeProvider time, ILogger<TokenStore> logger)
{
    // Fornyer litt før tokenet går ut, så et kall ikke rekker å feile underveis
    private static readonly TimeSpan RefreshMargin = TimeSpan.FromMinutes(1);

    // Refresh-tokenet fra Identity varer i 14 dager. Eldre økter kan uansett ikke fornyes.
    private static readonly TimeSpan MaxIdle = TimeSpan.FromDays(14);

    private readonly ConcurrentDictionary<string, Session> _sessions = new();

    public string Create(TokenResponse tokens)
    {
        RemoveStale();
        var id = Guid.NewGuid().ToString("N");
        _sessions[id] = new Session(tokens, time.GetUtcNow());
        return id;
    }

    public bool Exists(string? sessionId) => sessionId is not null && _sessions.ContainsKey(sessionId);

    public void Remove(string? sessionId)
    {
        if (sessionId is not null) _sessions.TryRemove(sessionId, out _);
    }

    // Gir et gyldig access-token for økta, eller null hvis økta ikke finnes eller ikke kunne fornyes.
    public async Task<string?> GetAccessTokenAsync(string? sessionId)
    {
        if (sessionId is null || !_sessions.TryGetValue(sessionId, out var session)) return null;

        // Bare ett kall om gangen får fornye tokenet for en økt
        await session.Lock.WaitAsync();
        try
        {
            if (time.GetUtcNow() < session.ExpiresAt - RefreshMargin) return session.Tokens.AccessToken;

            var renewed = await RefreshAsync(session.Tokens.RefreshToken);
            if (renewed is null)
            {
                _sessions.TryRemove(sessionId, out _);
                return null;
            }

            session.Update(renewed, time.GetUtcNow());
            return renewed.AccessToken;
        }
        finally
        {
            session.Lock.Release();
        }
    }

    private async Task<TokenResponse?> RefreshAsync(string refreshToken)
    {
        try
        {
            var http = httpFactory.CreateClient(ApiHttpClient.Name);
            using var response = await http.PostAsJsonAsync("api/auth/refresh", new { refreshToken });
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<TokenResponse>()
                : null;
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "Kunne ikke fornye tokenet mot API-et.");
            return null;
        }
    }

    private void RemoveStale()
    {
        var limit = time.GetUtcNow() - MaxIdle;
        foreach (var (id, session) in _sessions)
        {
            if (session.RenewedAt < limit) _sessions.TryRemove(id, out _);
        }
    }

    private sealed class Session(TokenResponse tokens, DateTimeOffset now)
    {
        public SemaphoreSlim Lock { get; } = new(1, 1);
        public TokenResponse Tokens { get; private set; } = tokens;
        public DateTimeOffset RenewedAt { get; private set; } = now;
        public DateTimeOffset ExpiresAt { get; private set; } = now.AddSeconds(tokens.ExpiresIn);

        public void Update(TokenResponse tokens, DateTimeOffset now)
        {
            Tokens = tokens;
            RenewedAt = now;
            ExpiresAt = now.AddSeconds(tokens.ExpiresIn);
        }
    }
}

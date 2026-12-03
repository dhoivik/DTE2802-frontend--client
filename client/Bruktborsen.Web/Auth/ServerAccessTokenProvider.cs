using Bruktborsen.Web.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace Bruktborsen.Web.Auth;

// Finner tokenet til brukeren som komponenten rendres for.
// AuthenticationStateProvider virker både ved statisk rendering (fra HTTP-forespørselen)
// og i en interaktiv server-krets (SignalR), der det ikke finnes noen HttpContext.
public sealed class ServerAccessTokenProvider(AuthenticationStateProvider authState, TokenStore store)
    : IAccessTokenProvider
{
    public async Task<string?> GetAccessTokenAsync()
    {
        var user = (await authState.GetAuthenticationStateAsync()).User;
        return user.Identity?.IsAuthenticated == true
            ? await store.GetAccessTokenAsync(user.GetSessionId())
            : null;
    }
}

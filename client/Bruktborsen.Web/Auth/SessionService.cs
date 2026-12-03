using System.Net.Http.Json;
using System.Security.Claims;
using Bruktborsen.Web.Client.Models;
using Bruktborsen.Web.Client.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Bruktborsen.Web.Auth;

// Logger inn, registrerer og logger ut mot API-et, og setter eller fjerner cookien.
// Brukes bare fra statisk rendrede sider, fordi en cookie må settes i et vanlig HTTP-svar.
public sealed class SessionService(IHttpClientFactory httpFactory, TokenStore store)
{
    // Returnerer null når det gikk bra, ellers en melding til brukeren.
    public async Task<string?> SignInAsync(HttpContext context, string email, string password)
    {
        var http = httpFactory.CreateClient(ApiHttpClient.Name);

        TokenResponse? tokens;
        try
        {
            using var response = await http.PostAsJsonAsync("api/auth/login", new { email, password });
            if (!response.IsSuccessStatusCode) return "Feil e-post eller passord.";
            tokens = await response.Content.ReadFromJsonAsync<TokenResponse>();
        }
        catch (HttpRequestException)
        {
            return NoContact;
        }

        if (tokens is null) return NoContact;

        // Henter navn og roller med det nye tokenet
        var me = await AccountFor(http, tokens.AccessToken).GetMeAsync();
        if (!me.IsSuccess) return me.Error!.Message;

        await SetCookieAsync(context, me.Value!, tokens);
        return null;
    }

    // Registrerer brukeren, logger inn og lagrer navnet.
    // /api/auth/register tar bare e-post og passord, så navnet settes med PUT /api/auth/me etterpå.
    public async Task<ApiError?> RegisterAsync(HttpContext context, string fullName, string email, string password)
    {
        var http = httpFactory.CreateClient(ApiHttpClient.Name);

        TokenResponse? tokens;
        try
        {
            using var register = await http.PostAsJsonAsync("api/auth/register", new { email, password });
            if (!register.IsSuccessStatusCode)
                return IdentityErrors.Translate(await ApiErrorReader.ReadAsync(register));

            using var login = await http.PostAsJsonAsync("api/auth/login", new { email, password });
            tokens = login.IsSuccessStatusCode ? await login.Content.ReadFromJsonAsync<TokenResponse>() : null;
        }
        catch (HttpRequestException)
        {
            return new ApiError(0, NoContact);
        }

        if (tokens is null) return new ApiError(0, "Brukeren ble opprettet, men innloggingen feilet. Prøv å logge inn.");

        var me = await AccountFor(http, tokens.AccessToken).UpdateNameAsync(fullName);
        if (!me.IsSuccess) return me.Error;

        await SetCookieAsync(context, me.Value!, tokens);
        return null;
    }

    public async Task SignOutAsync(HttpContext context)
    {
        store.Remove(context.User.GetSessionId());
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    private async Task SetCookieAsync(HttpContext context, UserInfoDto user, TokenResponse tokens)
    {
        var displayName = string.IsNullOrWhiteSpace(user.FullName) ? user.Email : user.FullName;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, displayName),
            new(ClaimTypes.Email, user.Email),
            new(AppClaims.SessionId, store.Create(tokens))
        };
        claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await context.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });
    }

    // Gjenbruker AccountApi fra klientprosjektet med et token som ikke ligger i noen økt ennå
    private static AccountApi AccountFor(HttpClient http, string accessToken) =>
        new(new ApiClient(http, new FixedToken(accessToken)));

    private const string NoContact = "Får ikke kontakt med Bruktbørsen akkurat nå. Prøv igjen om litt.";

    private sealed class FixedToken(string token) : IAccessTokenProvider
    {
        public Task<string?> GetAccessTokenAsync() => Task.FromResult<string?>(token);
    }
}

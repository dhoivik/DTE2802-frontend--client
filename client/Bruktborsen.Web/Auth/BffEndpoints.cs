using System.Net.Http.Headers;
using Microsoft.AspNetCore.Diagnostics;

namespace Bruktborsen.Web.Auth;

// Videresender API-kall fra komponenter som kjører i nettleseren (WebAssembly).
// Nettleseren kaller /bff/api/..., og serveren sender kallet videre til API-et med brukerens token.
// Slik trenger nettleseren aldri selve tokenet, bare innloggings-cookien.
public static class BffEndpoints
{
    // Må følge med på alle kall. En annen nettside kan ikke sette egne headere på tvers av
    // opphav uten at CORS tillater det, så dette hindrer forfalskede kall (CSRF).
    public const string RequiredHeader = "X-Bff";

    public static void MapBff(this IEndpointRouteBuilder app) =>
        app.Map("/bff/{**path}", ForwardAsync).DisableAntiforgery();

    private static async Task ForwardAsync(
        HttpContext context, string? path, IHttpClientFactory httpFactory, TokenStore store)
    {
        // Feil herfra skal være rene statuskoder, ikke HTML-feilsiden
        if (context.Features.Get<IStatusCodePagesFeature>() is { } statusPages) statusPages.Enabled = false;

        if (!context.Request.Headers.ContainsKey(RequiredHeader) || !IsAllowed(path))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        using var request = new HttpRequestMessage(
            new HttpMethod(context.Request.Method), path + context.Request.QueryString);

        if (context.Request.ContentLength > 0)
        {
            request.Content = new StreamContent(context.Request.Body);
            if (context.Request.ContentType is { } contentType)
                request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        }

        if (await store.GetAccessTokenAsync(context.User.GetSessionId()) is { } token)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            var http = httpFactory.CreateClient(ApiHttpClient.Name);
            using var response = await http.SendAsync(
                request, HttpCompletionOption.ResponseHeadersRead, context.RequestAborted);

            context.Response.StatusCode = (int)response.StatusCode;
            if (response.Content.Headers.ContentType is { } responseType)
                context.Response.ContentType = responseType.ToString();

            await response.Content.CopyToAsync(context.Response.Body, context.RequestAborted);
        }
        catch (HttpRequestException)
        {
            context.Response.StatusCode = StatusCodes.Status502BadGateway;
        }
    }

    // Bare API-ruter slippes gjennom. Innlogging skal ikke kunne gjøres herfra,
    // for da ville tokenet havnet i nettleseren. /api/auth/me er det eneste unntaket.
    private static bool IsAllowed(string? path)
    {
        if (path is null || !path.StartsWith("api/", StringComparison.OrdinalIgnoreCase)) return false;
        if (!path.StartsWith("api/auth/", StringComparison.OrdinalIgnoreCase)) return true;
        return path.Equals("api/auth/me", StringComparison.OrdinalIgnoreCase);
    }
}

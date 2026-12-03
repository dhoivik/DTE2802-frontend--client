using Bruktborsen.Web.Client.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Bruktborsen.Web.Auth;

public static class AuthSetup
{
    public const string LoginPath = "/logg-inn";
    public const string LogoutPath = "/logg-ut";

    public static IServiceCollection AddBruktborsenAuth(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<TokenStore>();
        services.AddScoped<SessionService>();
        services.AddScoped<IAccessTokenProvider, ServerAccessTokenProvider>();

        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "bruktborsen";
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.LoginPath = LoginPath;
                options.AccessDeniedPath = "/ingen-tilgang";
                options.ReturnUrlParameter = "returnUrl";
                options.ExpireTimeSpan = TimeSpan.FromDays(14);
                options.SlidingExpiration = true;

                // Cookien er bare gyldig så lenge serveren har tokenene til økta.
                // Mangler de (f.eks. etter omstart), logges brukeren ut.
                options.Events.OnValidatePrincipal = async context =>
                {
                    var store = context.HttpContext.RequestServices.GetRequiredService<TokenStore>();
                    if (store.Exists(context.Principal?.GetSessionId())) return;

                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                };
            });

        services.AddAuthorization();
        services.AddCascadingAuthenticationState();
        return services;
    }

    // Utlogging er et vanlig skjema med POST, slik at det virker fra alle sider uansett render mode.
    public static void MapLogout(this IEndpointRouteBuilder app) =>
        app.MapPost(LogoutPath, async (HttpContext context, SessionService sessions, [FromForm] string? returnUrl) =>
        {
            await sessions.SignOutAsync(context);
            return Results.LocalRedirect("/");
        });
}

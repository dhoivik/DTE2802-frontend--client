using System.Security.Claims;

namespace Bruktborsen.Web.Auth;

public static class AppClaims
{
    // Nøkkelen til brukerens tokener i TokenStore
    public const string SessionId = "bb:session";

    public static string? GetSessionId(this ClaimsPrincipal user) => user.FindFirstValue(SessionId);
}

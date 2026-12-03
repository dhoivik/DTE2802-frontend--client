namespace Bruktborsen.Web.Auth;

// Adressen brukeren skal tilbake til etter innlogging
public static class ReturnUrls
{
    // Godtar bare adresser på denne siden, så lenka ikke kan brukes til å sende folk andre steder
    public static string Safe(string? returnUrl) =>
        returnUrl is { Length: > 0 }
        && returnUrl[0] == '/'
        && !returnUrl.StartsWith("//")
        && !returnUrl.StartsWith("/\\")
            ? returnUrl
            : "/";

    public static string Append(string path, string? returnUrl) =>
        Safe(returnUrl) == "/" ? path : $"{path}?returnUrl={Uri.EscapeDataString(returnUrl!)}";
}

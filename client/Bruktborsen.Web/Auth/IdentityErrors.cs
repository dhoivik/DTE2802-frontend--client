using Bruktborsen.Web.Client.Services;

namespace Bruktborsen.Web.Auth;

// /api/auth/register kommer fra ASP.NET Core Identity og svarer med engelske feilmeldinger.
// Feilkodene er faste, så de oversettes her.
public static class IdentityErrors
{
    private static readonly Dictionary<string, string> Messages = new()
    {
        ["DuplicateUserName"] = "Det finnes allerede en bruker med denne e-postadressen.",
        ["DuplicateEmail"] = "Det finnes allerede en bruker med denne e-postadressen.",
        ["InvalidEmail"] = "E-postadressen er ikke gyldig.",
        ["PasswordTooShort"] = "Passordet må ha minst 6 tegn.",
        ["PasswordRequiresDigit"] = "Passordet må inneholde minst ett tall.",
        ["PasswordRequiresLower"] = "Passordet må inneholde minst én liten bokstav.",
        ["PasswordRequiresUpper"] = "Passordet må inneholde minst én stor bokstav.",
        ["PasswordRequiresNonAlphanumeric"] = "Passordet må inneholde minst ett spesialtegn, for eksempel ! eller #.",
        ["PasswordRequiresUniqueChars"] = "Passordet må inneholde flere ulike tegn."
    };

    public static ApiError Translate(ApiError error)
    {
        var translated = error.FieldErrors.Keys
            .Select(code => Messages.GetValueOrDefault(code))
            .Where(message => message is not null)
            .Distinct()
            .ToList();

        return translated.Count == 0
            ? error with { Message = "Kunne ikke opprette brukeren. Sjekk e-post og passord." }
            : error with { Message = string.Join(" ", translated) };
    }
}

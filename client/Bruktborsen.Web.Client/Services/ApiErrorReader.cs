using System.Net.Http.Json;
using System.Text.Json;

namespace Bruktborsen.Web.Client.Services;

// Gjør et feilsvar fra API-et om til en ApiError.
// API-et svarer med ProblemDetails: forretningsfeil har en norsk melding i "detail",
// valideringsfeil har "errors" med en liste meldinger per felt.
public static class ApiErrorReader
{
    public static async Task<ApiError> ReadAsync(HttpResponseMessage response)
    {
        var status = (int)response.StatusCode;
        Problem? problem = null;
        try
        {
            problem = await response.Content.ReadFromJsonAsync<Problem>(ApiClient.JsonOptions);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            // Svaret hadde ikke JSON-innhold (typisk 401 og 403). Da brukes standardmeldingen.
        }

        if (problem?.Errors is { Count: > 0 } errors)
        {
            return new ApiError(status, errors.Values.SelectMany(m => m).FirstOrDefault() ?? DefaultMessage(status))
            {
                FieldErrors = errors
            };
        }

        return new ApiError(status, string.IsNullOrWhiteSpace(problem?.Detail) ? DefaultMessage(status) : problem.Detail);
    }

    private static string DefaultMessage(int status) => status switch
    {
        400 => "Noe i forespørselen var ugyldig.",
        401 => "Du må logge inn for å gjøre dette.",
        403 => "Du har ikke tilgang til dette.",
        404 => "Fant ikke det du lette etter.",
        409 => "Handlingen kan ikke utføres slik situasjonen er nå.",
        _ => "Noe gikk galt. Prøv igjen om litt."
    };

    private sealed record Problem(string? Detail, Dictionary<string, string[]>? Errors);
}

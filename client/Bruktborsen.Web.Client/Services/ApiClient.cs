using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bruktborsen.Web.Client.Services;

// Felles lag for alle kall mot API-et: JSON, token og oversetting av feil.
// Samme klasse brukes på serveren (direkte mot API-et) og i nettleseren (via /bff/).
// Forskjellen ligger bare i base-adressen til HttpClient og om det finnes en tokenleverandør.
public class ApiClient(HttpClient http, IAccessTokenProvider? tokens = null)
{
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public Task<ApiResult<T>> GetAsync<T>(string path) =>
        SendAsync<T>(HttpMethod.Get, path);

    public Task<ApiResult<T>> PostAsync<T>(string path, object? body = null) =>
        SendAsync<T>(HttpMethod.Post, path, body);

    public Task<ApiResult<T>> PutAsync<T>(string path, object body) =>
        SendAsync<T>(HttpMethod.Put, path, body);

    public Task<ApiResult<Nothing>> DeleteAsync(string path) =>
        SendAsync<Nothing>(HttpMethod.Delete, path);

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
            request.Content = JsonContent.Create(body, body.GetType(), options: JsonOptions);

        if (tokens is not null && await tokens.GetAccessTokenAsync() is { } token)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            using var response = await http.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return ApiResult<T>.Failure(await ApiErrorReader.ReadAsync(response));

            if (typeof(T) == typeof(Nothing) || response.Content.Headers.ContentLength == 0)
                return ApiResult<T>.Success(default);

            return ApiResult<T>.Success(await response.Content.ReadFromJsonAsync<T>(JsonOptions));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return ApiResult<T>.Failure(new ApiError(0, "Får ikke kontakt med Bruktbørsen akkurat nå. Prøv igjen om litt."));
        }
    }
}

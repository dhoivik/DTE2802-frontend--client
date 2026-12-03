using Bruktborsen.Web.Client.Models;

namespace Bruktborsen.Web.Client.Services;

public class ListingsApi(ApiClient api)
{
    // Bare aktive annonser
    public Task<ApiResult<List<ListingDto>>> SearchAsync(ListingQuery query) =>
        api.GetAsync<List<ListingDto>>("api/listings" + query.ToQueryString());

    public Task<ApiResult<ListingDetailsDto>> GetAsync(int id) =>
        api.GetAsync<ListingDetailsDto>($"api/listings/{id}");

    // Egne annonser, alle statuser
    public Task<ApiResult<List<ListingDto>>> GetMineAsync() =>
        api.GetAsync<List<ListingDto>>("api/listings/my");

    public Task<ApiResult<ListingDetailsDto>> CreateAsync(ListingRequest request) =>
        api.PostAsync<ListingDetailsDto>("api/listings", request);

    public Task<ApiResult<ListingDetailsDto>> UpdateAsync(int id, ListingRequest request) =>
        api.PutAsync<ListingDetailsDto>($"api/listings/{id}", request);

    // Setter status til Removed. Annonsen slettes ikke.
    public Task<ApiResult<Nothing>> RemoveAsync(int id) =>
        api.DeleteAsync($"api/listings/{id}");
}

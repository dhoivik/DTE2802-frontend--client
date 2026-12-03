using Bruktborsen.Web.Client.Models;

namespace Bruktborsen.Web.Client.Services;

public class FavoritesApi(ApiClient api)
{
    public Task<ApiResult<List<FavoriteDto>>> GetAllAsync() =>
        api.GetAsync<List<FavoriteDto>>("api/favorites");

    public Task<ApiResult<FavoriteDto>> AddAsync(int listingId) =>
        api.PostAsync<FavoriteDto>($"api/favorites/{listingId}");

    public Task<ApiResult<Nothing>> RemoveAsync(int listingId) =>
        api.DeleteAsync($"api/favorites/{listingId}");
}

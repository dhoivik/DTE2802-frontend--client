using Bruktborsen.Web.Client.Models;

namespace Bruktborsen.Web.Client.Services;

public class CategoriesApi(ApiClient api)
{
    public Task<ApiResult<List<CategoryDto>>> GetAllAsync() =>
        api.GetAsync<List<CategoryDto>>("api/categories");

    // Resten krever Admin

    public Task<ApiResult<CategoryDto>> CreateAsync(CategoryRequest request) =>
        api.PostAsync<CategoryDto>("api/categories", request);

    public Task<ApiResult<CategoryDto>> UpdateAsync(int id, CategoryRequest request) =>
        api.PutAsync<CategoryDto>($"api/categories/{id}", request);

    public Task<ApiResult<Nothing>> DeleteAsync(int id) =>
        api.DeleteAsync($"api/categories/{id}");
}

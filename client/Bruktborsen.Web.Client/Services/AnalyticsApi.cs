using Bruktborsen.Web.Client.Models;

namespace Bruktborsen.Web.Client.Services;

public class AnalyticsApi(ApiClient api)
{
    // Krever innlogging
    public Task<ApiResult<PriceSuggestionDto>> GetPriceSuggestionAsync(int categoryId, Condition condition) =>
        api.GetAsync<PriceSuggestionDto>($"api/analytics/price-suggestion?categoryId={categoryId}&condition={condition}");

    public Task<ApiResult<CategoryStatsDto>> GetCategoryStatsAsync(int categoryId) =>
        api.GetAsync<CategoryStatsDto>($"api/analytics/categories/{categoryId}/stats");

    public Task<ApiResult<List<CategoryStatsDto>>> GetOverviewAsync() =>
        api.GetAsync<List<CategoryStatsDto>>("api/analytics/overview");

    public Task<ApiResult<PriceHistoryDto>> GetPriceHistoryAsync(int listingId) =>
        api.GetAsync<PriceHistoryDto>($"api/analytics/listings/{listingId}/price-history");
}

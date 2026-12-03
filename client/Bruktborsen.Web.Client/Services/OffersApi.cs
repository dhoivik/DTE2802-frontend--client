using Bruktborsen.Web.Client.Models;

namespace Bruktborsen.Web.Client.Services;

public class OffersApi(ApiClient api)
{
    // Bud jeg har gitt
    public Task<ApiResult<List<OfferDto>>> GetMineAsync() =>
        api.GetAsync<List<OfferDto>>("api/offers/my");

    // Bud på mine annonser (tillegg i API-et i del 2)
    public Task<ApiResult<List<OfferDto>>> GetReceivedAsync() =>
        api.GetAsync<List<OfferDto>>("api/offers/received");

    // Bare selger får svar. Andre får 403.
    public Task<ApiResult<List<OfferDto>>> GetForListingAsync(int listingId) =>
        api.GetAsync<List<OfferDto>>($"api/listings/{listingId}/offers");

    public Task<ApiResult<OfferDto>> CreateAsync(int listingId, int amount) =>
        api.PostAsync<OfferDto>($"api/listings/{listingId}/offers", new CreateOfferRequest(amount));

    public Task<ApiResult<OfferDto>> AcceptAsync(int offerId) =>
        api.PostAsync<OfferDto>($"api/offers/{offerId}/accept");

    public Task<ApiResult<OfferDto>> RejectAsync(int offerId) =>
        api.PostAsync<OfferDto>($"api/offers/{offerId}/reject");

    public Task<ApiResult<OfferDto>> WithdrawAsync(int offerId) =>
        api.PostAsync<OfferDto>($"api/offers/{offerId}/withdraw");
}

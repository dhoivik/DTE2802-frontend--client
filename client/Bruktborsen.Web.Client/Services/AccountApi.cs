using Bruktborsen.Web.Client.Models;

namespace Bruktborsen.Web.Client.Services;

// Innlogget bruker. Selve innloggingen (login, register, refresh) skjer bare på serveren.
public class AccountApi(ApiClient api)
{
    public Task<ApiResult<UserInfoDto>> GetMeAsync() =>
        api.GetAsync<UserInfoDto>("api/auth/me");

    // Tillegg i API-et i del 2
    public Task<ApiResult<UserInfoDto>> UpdateNameAsync(string fullName) =>
        api.PutAsync<UserInfoDto>("api/auth/me", new UpdateProfileRequest(fullName));
}

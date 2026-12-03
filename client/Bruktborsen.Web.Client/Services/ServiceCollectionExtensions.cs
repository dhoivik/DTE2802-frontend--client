using Microsoft.Extensions.DependencyInjection;

namespace Bruktborsen.Web.Client.Services;

public static class ServiceCollectionExtensions
{
    // Tjenestene som komponentene bruker. Registreres likt på serveren og i nettleseren.
    // ApiClient registreres av hvert prosjekt for seg, siden base-adressen er forskjellig.
    public static IServiceCollection AddBruktborsenApi(this IServiceCollection services)
    {
        services.AddScoped<ListingsApi>();
        services.AddScoped<OffersApi>();
        services.AddScoped<FavoritesApi>();
        services.AddScoped<CategoriesApi>();
        services.AddScoped<AnalyticsApi>();
        services.AddScoped<AccountApi>();
        return services;
    }
}

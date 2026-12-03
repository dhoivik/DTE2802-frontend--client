namespace Bruktborsen.Web.Client.Services;

// Gir tokenet som skal sendes til API-et. Bare serveren har en implementasjon.
// I nettleseren går kallene via Blazor-serveren, som legger på tokenet selv.
public interface IAccessTokenProvider
{
    Task<string?> GetAccessTokenAsync();
}

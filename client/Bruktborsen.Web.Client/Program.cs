using Bruktborsen.Web.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// I nettleseren går alle API-kall via Blazor-serveren (/bff/), som legger på tokenet.
// Innloggings-cookien følger med automatisk fordi kallet går til samme adresse som siden.
builder.Services.AddScoped(_ => new ApiClient(new HttpClient
{
    BaseAddress = new Uri(new Uri(builder.HostEnvironment.BaseAddress), "bff/")
}));
builder.Services.AddBruktborsenApi();

await builder.Build().RunAsync();

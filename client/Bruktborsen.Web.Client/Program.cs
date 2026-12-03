using Bruktborsen.Web.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// I nettleseren går alle API-kall via Blazor-serveren (/bff/), som legger på tokenet.
// Innloggings-cookien følger med automatisk fordi kallet går til samme adresse som siden.
builder.Services.AddScoped(_ =>
{
    var http = new HttpClient { BaseAddress = new Uri(new Uri(builder.HostEnvironment.BaseAddress), "bff/") };
    http.DefaultRequestHeaders.Add("X-Bff", "1");
    return new ApiClient(http);
});
builder.Services.AddBruktborsenApi();

// Innlogget bruker kommer ferdig fra serveren sammen med siden (se Program.cs i serverprosjektet)
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();

await builder.Build().RunAsync();

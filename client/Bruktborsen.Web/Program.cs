using Bruktborsen.Web.Auth;
using Bruktborsen.Web.Client.Services;
using Bruktborsen.Web.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents()
    // Sender innlogget bruker (navn, id og roller) med til komponenter som kjører i nettleseren
    .AddAuthenticationStateSerialization(options => options.SerializeAllClaims = true);

// API-et fra del 1. Adressen ligger i appsettings.json.
var apiBaseUrl = builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Api:BaseUrl mangler i appsettings.json.");
builder.Services.AddHttpClient(ApiHttpClient.Name, http => http.BaseAddress = new Uri(apiBaseUrl));

// På serveren kaller ApiClient API-et direkte, med tokenet til innlogget bruker
builder.Services.AddScoped(services => new ApiClient(
    services.GetRequiredService<IHttpClientFactory>().CreateClient(ApiHttpClient.Name),
    services.GetRequiredService<IAccessTokenProvider>()));
builder.Services.AddBruktborsenApi();

builder.Services.AddBruktborsenAuth();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapBff();
app.MapLogout();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Bruktborsen.Web.Client._Imports).Assembly);

app.Run();

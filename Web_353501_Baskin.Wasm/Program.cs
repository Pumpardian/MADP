using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Web_353501_Baskin.Wasm;
using Web_353501_Baskin.Wasm.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var api = builder.Configuration["ApiSettings:BaseUrl"];
if (String.IsNullOrEmpty(api))
{
    throw new InvalidOperationException("Api setting are not configured");
}

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7126/") });

builder.Services.AddScoped<IDataService, DataService>();

builder.Services.AddOidcAuthentication(options =>
{
    // Configure your authentication provider options here.
    // For more information, see https://aka.ms/blazor-standalone-auth
    builder.Configuration.Bind("Keycloak", options.ProviderOptions);
});

await builder.Build().RunAsync();

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Serilog;
using Web_353501_Baskin.UI.Extensions;
using Web_353501_Baskin.UI.Middleware;
using Web_353501_Baskin.UI.Models;
using Web_353501_Baskin.UI.Services.CartService;

var builder = WebApplication.CreateBuilder(args);
var api = builder.Configuration.GetValue<string>("UriData:ApiUri");

var keycloakData = builder.Configuration.GetSection("Keycloak").Get<KeycloakData>();
if (keycloakData == null)
{
    throw new InvalidOperationException("Keycloak configuration is not set.");
}

builder.Services.AddControllersWithViews();
builder.RegisterCustomServices();

builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(opt => opt.BaseAddress = new Uri(api + "categories"));
builder.Services.AddHttpClient<IProductService, ApiProductService>(opt => opt.BaseAddress = new Uri(api + "items"));
builder.Services.AddHttpContextAccessor();

builder.Services.AddRazorPages();

builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = "keycloak";
                })
                .AddCookie()
                .AddOpenIdConnect("keycloak", options =>
                {
                    options.Authority = $"{keycloakData.Host}/auth/realms/{keycloakData.Realm}";
                    options.ClientId = keycloakData.ClientId;
                    options.ClientSecret = keycloakData.ClientSecret;
                    options.ResponseType = OpenIdConnectResponseType.Code;
                    options.Scope.Add("openid");
                    options.SaveTokens = true;
                    options.RequireHttpsMetadata = false;
                    options.MetadataAddress = $"{keycloakData.Host}/realms/{keycloakData.Realm}/.well-known/openid-configuration";
                });

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddScoped<Cart>(SessionCart.GetCart);

builder.Services.AddAuthorization(options =>
                    options.AddPolicy("admin", p => p.RequireRole("POWER-USER")));


var logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddSerilog();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages().RequireAuthorization("admin");

app.UseSession();

app.UseMiddleware<SerilogLoggerMiddleware>();

app.Run();

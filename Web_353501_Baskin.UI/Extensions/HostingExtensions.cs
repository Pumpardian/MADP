using Microsoft.AspNetCore.Authentication.Cookies;
using Web_353501_Baskin.UI.Models;
using Web_353501_Baskin.UI.Services.Authentication;
using Web_353501_Baskin.UI.Services.CartService;
using Web_353501_Baskin.UI.Services.FileService;

namespace Web_353501_Baskin.UI.Extensions
{
    public static class HostingExtensions
    {
        public static void RegisterCustomServices(this WebApplicationBuilder builder)
        {
            builder.Services
                .Configure<KeycloakData>(builder.Configuration.GetSection("Keycloak"))
                .AddHttpClient<ITokenAccessor, KeycloakTokenAccessor>();

            builder.Services.AddHttpClient<IFileService, LocalFileService>(opt =>
            {
                opt.BaseAddress = new Uri(builder.Configuration["UriData:ApiUri"] + "Files");
            });
        }
    }
}

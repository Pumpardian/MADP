using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.AccessControl;
using Web_353501_Baskin.API.Data;
using Web_353501_Baskin.API.EndPoints;
using Web_353501_Baskin.API.Models;

var builder = WebApplication.CreateBuilder(args);

var authServer = builder.Configuration.GetSection("AuthServer").Get<AuthServerData>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, o =>
{
    o.MetadataAddress = $"{authServer.Host}/realms/{authServer.Realm}/.well-known/openid-configuration";
    o.Authority = $"{authServer.Host}/realms/{authServer.Realm}";
    o.Audience = "account";
    o.RequireHttpsMetadata = false;
});

builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("admin", p => p.RequireRole("POWER-USER"));
});

builder.Services.AddControllers();

builder.Services.AddOpenApi();



builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin", builder =>
    {
        builder.WithOrigins("https://localhost:7126")
               .AllowAnyHeader()
               .AllowAnyMethod()
               .AllowCredentials();
    });
});


builder.Services.AddMediatR(configuration => configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

builder.Services.AddHybridCache();
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.InstanceName = "Web_353501_Baskin";
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

await DbInitializer.SeedData(app);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
};

app.UseHttpsRedirection();

app.MapControllers();

app.UseStaticFiles();

app.MapStaticAssets();

app.MapItemEndpoints();

app.MapCategoryEndpoints();

app.UseAuthentication();
app.UseAuthorization();

app.UseSession();

app.UseCors("AllowSpecificOrigin");

app.Run();

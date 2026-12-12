using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Replaces the <appSettings> in Web.config.
var useMockData = builder.Configuration.GetValue<bool>("UseMockData");

// Replaces Autofac's ApplicationModule.
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

if (useMockData)
{
    builder.Services.AddSingleton<ICatalogService, CatalogServiceMock>();
}
else
{
    builder.Services.AddDbContext<CatalogDBContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("CatalogDBContext")));
    builder.Services.AddScoped<ICatalogService, CatalogService>();
    builder.Services.AddScoped<CatalogDBInitializer>();
}

var app = builder.Build();

// Replaces Database.SetInitializer(new CatalogDBInitializer()) in Global.asax.
if (!useMockData)
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<CatalogDBInitializer>().InitializeDatabase();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

// Web.config had <globalization culture="en-US" uiCulture="en-US" />.
app.UseRequestLocalization("en-US");
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// Replaces Session_Start in Global.asax: remember which machine served the session and when it began.
app.Use(async (context, next) =>
{
    if (context.Session.GetString("MachineName") is null)
    {
        context.Session.SetString("MachineName", Environment.MachineName);
        context.Session.SetString("SessionStartTime", DateTime.Now.ToString());
    }
    await next();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Catalog}/{action=Index}/{id?}");

app.Run();

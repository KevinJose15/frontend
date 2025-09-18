// FrontAuth.WebApp/Program.cs
using FrontAuth.WebApp.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Lee la base de la API desde appsettings.json
var apiBase = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7137/";

// Typed HttpClient para ApiService
builder.Services.AddHttpClient<ApiService>(client =>
{
    client.BaseAddress = new Uri(apiBase);
});

// Servicios propios
builder.Services.AddScoped<AuthService>();

// Cookie auth con esquema 'AuthCookie'
builder.Services
    .AddAuthentication("AuthCookie")
    .AddCookie("AuthCookie", o =>
    {
        o.LoginPath = "/Auth/Login";
        o.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();   // <-- antes de Authorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

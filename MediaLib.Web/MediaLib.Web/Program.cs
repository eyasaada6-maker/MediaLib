
using MediaLib.Web.Components;
using MediaLib.Web.Services;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// HttpClient pour communiquer avec MediaLib.Api
builder.Services.AddScoped(sp =>
    new HttpClient
    {
        BaseAddress = new Uri("https://localhost:7277/")
    });

// Enregistrement des services
builder.Services.AddScoped<LivreApiService>();
builder.Services.AddScoped<CategorieApiService>();
builder.Services.AddScoped<AuthApiService>();
builder.Services.AddScoped<EmpruntApiService>();
builder.Services.AddScoped<AuteurApiService>();
builder.Services.AddScoped<AdminApiService>();
builder.Services.AddAuthorizationCore();
builder.Services.AddAuthentication();

builder.Services.AddScoped<CustomAuthStateProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<CustomAuthStateProvider>());

// Configuration Blazor Interactive Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configuration HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AllowAnonymous();

app.Run();

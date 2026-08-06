using Microsoft.AspNetCore.Components.Authorization;
using VisualNotes.Web.Auth;
using VisualNotes.Web.Services;
using VisualNotes.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// 1. Registra os componentes Razor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2. Segurança de Componentes Blazor (sem middlewares HTTP)
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorizationCore();

// 3. Serviços da Aplicação
builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddTransient<JwtAuthorizationHandler>();
builder.Services.AddScoped<CategoryService>();

builder.Services.AddHttpClient("VisualNotesAPI", client =>
{
    client.BaseAddress = new Uri("http://localhost:5024/");
})
.AddHttpMessageHandler<JwtAuthorizationHandler>();

builder.Services.AddScoped(sp => 
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("VisualNotesAPI"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

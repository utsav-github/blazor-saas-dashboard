using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using ProjectManagement.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(o => o.DetailedErrors = builder.Environment.IsDevelopment());

// HttpClient pointed at API
builder.Services.AddHttpClient("API", client =>
{
    var apiBase = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5100";
    client.BaseAddress = new Uri(apiBase);
});

// Blazored LocalStorage for JWT
builder.Services.AddBlazoredLocalStorage();

// Auth state
builder.Services.AddScoped<JwtAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthStateProvider>());
builder.Services.AddAuthorizationCore();

// App services
builder.Services.AddScoped<AppAuthService>();
builder.Services.AddScoped<ProjectApiService>();
builder.Services.AddScoped<UserApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();

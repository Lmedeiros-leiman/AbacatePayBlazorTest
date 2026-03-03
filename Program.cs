using GatosPagosBlazor.Components;
using GatosPagos.Features.Cart;
using GatosPagos.Features.Payment;
using GatosPagos.Features.Store;
using AbacatePay.Sdk.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure AbacatePay SDK with HttpClient
builder.Services.AddAbacatePaySdk(options =>
{
    options.ApiKey = builder.Configuration["AbacatePay:ApiKey"] ?? string.Empty;
    options.IsDevMode = builder.Configuration.GetValue<bool>("AbacatePay:IsDevMode");
}, httpClient =>
{
    httpClient.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddScoped<CartService>();
builder.Services.AddSingleton<StoreCatalogService>();
builder.Services.AddScoped<TransactionHistoryService>();
builder.Services.AddScoped<PaymentService>();










var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

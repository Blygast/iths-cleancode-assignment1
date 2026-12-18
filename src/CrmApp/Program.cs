using CrmApp;
using CrmApp.Components;
using CrmApp.Data;
using CrmApp.Pricing;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<ICustomerRepository>(_ => new InMemoryCustomerRepository());
builder.Services.AddSingleton<INoteRepository>(_ => new InMemoryNoteRepository());
builder.Services.AddSingleton<ICustomerService, CustomerService>();
builder.Services.AddSingleton<INoteService, NoteService>();
builder.Services.AddSingleton<ICustomerReport, CustomerReport>();
builder.Services.AddSingleton<ICustomerValidator, CustomerValidator>();
builder.Services.AddSingleton<IWelcomeMailSender, ConsoleWelcomeMailSender>();
builder.Services.AddSingleton<IPriceRule, StandardPriceRule>();
builder.Services.AddSingleton<IPriceRule, PremiumPriceRule>();
builder.Services.AddSingleton<IPriceRule, VipPriceRule>();
builder.Services.AddSingleton<IPriceRule, StudentPriceRule>();
builder.Services.AddSingleton<IPriceCalculator, PriceCalculator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

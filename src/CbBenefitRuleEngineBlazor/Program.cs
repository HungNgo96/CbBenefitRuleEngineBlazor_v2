using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Components;
using CbBenefitRuleEngineBlazor.Components.Shared;
using CbBenefitRuleEngineBlazor.Infrastructure.Mock;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddScoped<BreadcrumbState>();
builder.Services.AddSingleton<InMemoryAppStore>();
builder.Services.AddScoped<ICatalogService, MockCatalogService>();
builder.Services.AddScoped<IEmployeeService, MockEmployeeService>();
builder.Services.AddScoped<IEmployeeBenefitService, MockEmployeeBenefitService>();
builder.Services.AddScoped<IBenefitRuleService, MockBenefitRuleService>();
builder.Services.AddScoped<IPriorityService, MockPriorityService>();
builder.Services.AddScoped<IPaymentInformationService, MockPaymentInformationService>();
builder.Services.AddScoped<IPaymentInformationDeletionService, MockPaymentInformationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

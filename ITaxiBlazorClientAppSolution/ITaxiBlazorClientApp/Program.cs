using App.Client.Contracts.Service;
using App.Client.Services;
using App.Contracts.Shared;
using ITaxiBlazorClientApp;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using System.Globalization;
using BlazorApp = ITaxiBlazorClientApp.App;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<BlazorApp>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddLocalization();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]) });
builder.Services.AddScoped<LocalizationService>();
builder.Services.AddScoped<DisabilityTypeService>();
builder.Services.AddScoped<CountryService>();
builder.Services.AddScoped<ICountryIsoCodeProvider>(
    sp => sp.GetRequiredService<CountryService>());

builder.Services.AddScoped<ICountryService>(
    sp => sp.GetRequiredService<CountryService>());
builder.Services.AddBlazorBootstrap();
var host = builder.Build();

//const string DefaultLanguage = "et-EE";

var js = host.Services.GetRequiredService<IJSRuntime>();

var localization = host.Services.GetRequiredService<LocalizationService>();
var defaultLanguage = await localization.GetLocalizationAsync();
var result =  await js.InvokeAsync<string?>("blazorCulture.get");

var isSupported = !string.IsNullOrWhiteSpace(result) && defaultLanguage?.SupportedUICultures.Contains(result) == true;
var cultureName = (isSupported
    ? result
    : defaultLanguage?.DefaultCulture)
    ?? CultureInfo.CurrentUICulture.Name;
var client = host.Services.GetRequiredService<HttpClient>();
client.DefaultRequestHeaders.AcceptLanguage.Clear();
client.DefaultRequestHeaders.AcceptLanguage.ParseAdd(cultureName);

var culture = new CultureInfo(cultureName);
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;
await host.RunAsync();


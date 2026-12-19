using ITaxiBlazorClientApp;
using BlazorApp = ITaxiBlazorClientApp.App;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Globalization;
using Microsoft.JSInterop;
using App.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<BlazorApp>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddLocalization();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]) });
builder.Services.AddScoped<LocalizationService>();

var host = builder.Build();
const string DefaultLanguage = "et-EE";

var js = host.Services.GetRequiredService<IJSRuntime>();
var result =  await js.InvokeAsync<string?>("blazorCulture.get");
var cultureName = string.IsNullOrWhiteSpace(result) ? DefaultLanguage : result;
var culture = new CultureInfo(cultureName);
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;
await host.RunAsync();


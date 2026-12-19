using App.Client.Services;
using App.Public.DTO.v1;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Globalization;

namespace ITaxiBlazorClientApp.Layout
{
    public partial class LanguageSwitcher
    {
        private readonly LocalizationDTO _localization = new();
        private readonly string? _selectedCulture = CultureInfo.DefaultThreadCurrentUICulture.Name;

      

        [Inject]
        private LocalizationService LocalizationService { get; set; } = default!;

        [Inject]
        private  IJSRuntime JSRuntime { get; set; } = default!;

        [Inject]
        private NavigationManager NavigationManager { get; set; } = default!;

        override 


    }
}

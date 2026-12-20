using App.Client.Services;
using App.Public.DTO.v1;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Globalization;

namespace ITaxiBlazorClientApp.Layout
{
    public partial class LanguageSwitcher
    {
        private  LocalizationDTO _localization = new();
        private string _selectedCulture = CultureInfo.CurrentUICulture.Name;

      

        [Inject]
        private LocalizationService LocalizationService { get; set; } = default!;

        [Inject]
        private  IJSRuntime JSRuntime { get; set; } = default!;

        [Inject]
        private NavigationManager NavigationManager { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            _localization = await LocalizationService.GetLocalizationAsync() ?? new LocalizationDTO();
        }

        private async Task ApplySelectedCultureAsync()
        {
            if ( CultureInfo.CurrentUICulture.NativeName != _selectedCulture)
            {
                await JSRuntime.InvokeVoidAsync("blazorCulture.set", _selectedCulture);

                NavigationManager.NavigateTo(NavigationManager.Uri, forceLoad: true);
            }
        }
    }
}

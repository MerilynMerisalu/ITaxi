using App.Public.DTO.v1;

namespace App.Client.Services
{
    public class LocalizationService
    {
        private readonly HttpClient _httpClient;

        public LocalizationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        
        public async Task<LocalizationDTO?>GetLocalizationAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<LocalizationDTO>("api/v1.0/Localization");
            return result;
        }
    }
}

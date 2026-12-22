using App.Client.Contracts.Service;
using App.Public.DTO.v1.AdminArea;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Client.Services
{
    public class DisabilityTypeService : IDisabilityTypeService
    {
        private readonly HttpClient _client;
        private const string ADDRESS = "api/v1.0/adminarea/disabilitytypes";

        public DisabilityTypeService(HttpClient client)
        {
            _client = client;
            
        }

        public async Task<List<DisabilityType?>> GetDisabilityTypesAsync()
        {
            var result = await _client.GetFromJsonAsAsyncEnumerable<DisabilityType>(_client.BaseAddress + ADDRESS ).ToListAsync();
           
            return result ?? new List<DisabilityType?>();
        }
    }
}

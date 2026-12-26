using App.Client.Contracts.Service;
using App.Public.DTO.v1.AdminArea;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace App.Client.Services
{
    public class CountryService : ICountryService
    {
        private readonly HttpClient _client;
        private const string _ADDRESS = "api/v1.0/adminarea/countries";
        public CountryService(HttpClient client)
        {
            _client = client;
        }


        public async Task<List<Country?>> GetCountriesAsync()
        {
            var result = await _client.GetFromJsonAsAsyncEnumerable<Country>(_client.BaseAddress + _ADDRESS).ToListAsync();
            return (result ?? new List<Country?>());
        }
    }
}

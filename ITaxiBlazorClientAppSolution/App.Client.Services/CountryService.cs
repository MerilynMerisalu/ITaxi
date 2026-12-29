using App.Client.Contracts.Service;
using App.Contracts.Shared;
using App.Public.DTO.v1.AdminArea;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace App.Client.Services
{
    public class CountryService : ICountryService, ICountryIsoCodeProvider
    {
        private List<Country?>? _countries;
        private readonly HttpClient _client;
        private const string _ADDRESS = "api/v1.0/adminarea/countries";
        public CountryService(HttpClient client)
        {
            _client = client;
        }


        public async Task<List<Country?>> GetCountriesAsync()
        {
            if (_countries != null)
            {
                return _countries;
            }
            _countries = await _client.GetFromJsonAsAsyncEnumerable<Country>(_client.BaseAddress + _ADDRESS).ToListAsync();
            return _countries;
        }

        public async Task<string?> FindIsoCodeByCountryIdAsync(Guid countryId)
        {
            return (await GetCountriesAsync())
         .FirstOrDefault(c => c != null && c.Id.Equals(countryId))
            ?.ISOCodeAlpha2;


        }
    }
}

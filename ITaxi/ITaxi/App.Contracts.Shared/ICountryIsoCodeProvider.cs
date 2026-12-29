using App.Public.DTO.v1.AdminArea;

namespace App.Contracts.Shared
{
    public interface ICountryIsoCodeProvider
    {
        Task<string?> FindIsoCodeByCountryIdAsync(Guid countryId);
    }
}

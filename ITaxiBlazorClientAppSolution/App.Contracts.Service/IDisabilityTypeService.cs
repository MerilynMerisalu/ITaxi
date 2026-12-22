using App.Public.DTO.v1.AdminArea;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Client.Contracts.Service
{
    public interface IDisabilityTypeService
    {
        Task<List<DisabilityType?>> GetDisabilityTypesAsync();
    }
}

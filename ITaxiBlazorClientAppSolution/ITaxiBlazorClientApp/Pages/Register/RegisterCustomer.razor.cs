using App.Client.Services;
using App.Public.DTO.v1.AdminArea;
using App.Public.DTO.v1.Identity;
using Microsoft.AspNetCore.Components;

namespace ITaxiBlazorClientApp.Pages.Register
{
    public partial class RegisterCustomer
    {
        
        private RegisterCustomerDTO Input { get; } = new();
        
        private List<DisabilityType?> DisabilityTypes { get; set; } = new();
        private List<Country?> Countries { get; set; } = new();
    }
}

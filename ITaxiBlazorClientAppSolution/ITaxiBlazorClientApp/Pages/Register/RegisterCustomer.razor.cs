using App.Client.Services;
using App.Public.DTO.v1.AdminArea;
using App.Public.DTO.v1.Identity;
using ITaxiBlazorClientApp.ViewModels;
using Microsoft.AspNetCore.Components;



namespace ITaxiBlazorClientApp.Pages.Register
{
    public partial class RegisterCustomer 
    {
        public RegisterCommon Common { get; set; }
        public Guid DisabilityTypeId { get; set; }
        private List<DisabilityType?> DisabilityTypes { get; set; } = new();
        private List<Country?> Countries { get; set; } = new();
    }
}

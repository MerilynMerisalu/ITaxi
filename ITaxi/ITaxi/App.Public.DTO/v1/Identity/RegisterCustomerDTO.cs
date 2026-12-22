using App.Resources.Areas.Identity.Pages.Account;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace App.Public.DTO.v1.Identity
{
    public class RegisterCustomerDTO: Register
    {
        [Display(ResourceType = typeof(CustomerRegister), Name = nameof(CustomerRegister.DisabilityType))]
        public Guid DisabilityTypeId { get; set; }
    }
}

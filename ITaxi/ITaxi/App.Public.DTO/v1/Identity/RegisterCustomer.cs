using App.Resources.Areas.Identity.Pages.Account;
using Base.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace App.Public.DTO.v1.Identity
{
    public class RegisterCustomer: Register
    {
        [Required(ErrorMessageResourceType = typeof(Common), ErrorMessageResourceName = nameof(Common.RequiredAttributeErrorMessage))]
        [Display(ResourceType = typeof(CustomerRegister), Name = nameof(CustomerRegister.DisabilityType))]
        public Guid? DisabilityTypeId { get; set; }

        
    }
}

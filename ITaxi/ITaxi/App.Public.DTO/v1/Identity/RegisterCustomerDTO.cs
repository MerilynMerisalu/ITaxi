using System;
using System.Collections.Generic;
using System.Text;

namespace App.Public.DTO.v1.Identity
{
    public class RegisterCustomerDTO: Register
    {
        public Guid DisabilityTypeId { get; set; }
    }
}

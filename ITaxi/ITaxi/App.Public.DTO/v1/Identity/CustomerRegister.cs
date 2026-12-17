using System;
using System.Collections.Generic;
using System.Text;

namespace App.Public.DTO.v1.Identity
{
    public class RegisterCustomer: Register
    {
        public Guid DisabilityTypeId { get; set; }
    }
}

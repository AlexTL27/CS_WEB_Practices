using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Persons
{
    public class UpdatePersonDto
    {
        public Guid id;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

    }
}
 
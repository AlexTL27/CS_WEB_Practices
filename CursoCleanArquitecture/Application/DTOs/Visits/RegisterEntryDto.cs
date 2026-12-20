using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Visits
{
    public class RegisterEntryDto
    {
        public Guid? PersonGuid { get; set; }
        public string? code { get; set; }

        public DateTime? EntryTime { get; set; }

    }
}

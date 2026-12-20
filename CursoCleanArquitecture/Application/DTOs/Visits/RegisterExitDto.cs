using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Visits
{
    public class RegisterExitDto
    {
        public Guid? visitId { get; set; }
        public string? code { get; set; }
        
        //Es nulo exitTime, porque la fecha de salida u entrada se calcula con utcNow al momento de llamar al metodo
        public DateTime? ExitTime { get; set; }
    }
}

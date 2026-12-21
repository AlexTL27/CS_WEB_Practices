using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.PalabrasDTOs
{
    public class TryClaimDto
    {
        public string PalabraRecibida { get; set; } = string.Empty;
        public int EncontradaPor { get; private set; }
    }
}

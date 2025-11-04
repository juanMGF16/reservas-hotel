using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class PersonaSelectDto : BaseDto
    {
        public string NombreCompleto { get; set; } = default!;
        public string DocumentoIdentidad { get; set; } = default!;
        public string Telefono { get; set; } = default!;
        public string Email { get; set; }
        public bool Active { get; set; }
    }
}

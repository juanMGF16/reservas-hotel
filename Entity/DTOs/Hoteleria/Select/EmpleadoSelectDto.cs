using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class EmpleadoSelectDto : BaseDto
    {
        public int PersonaId { get; set; }
        public string NombrePersona { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Cargo { get; set; }
    }
}

using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class Empleado : BaseModel
    {
        public int PersonaId { get; set; }
        public string Cargo { get; set; } = default!;

        public Persona Persona { get; set; } = default!;
    }
}

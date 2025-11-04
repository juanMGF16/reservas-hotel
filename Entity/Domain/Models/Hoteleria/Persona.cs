using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class Persona : BaseModel
    {
        public string NombreCompleto { get; set; } = default!;
        public string DocumentoIdentidad { get; set; } = default!;
        public string Telefono { get; set; } = default!;
        public string Email { get; set; } = default!;

        public ICollection<Cliente> Cliente { get; set; } = new List<Cliente>();
        public ICollection<Empleado> Empleado { get; set; } = new List<Empleado>();

    }
}

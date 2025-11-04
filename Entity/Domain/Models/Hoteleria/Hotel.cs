using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class Hotel : BaseModelGeneric
    {
        public string Direccion { get; set; } = default!;
        public string Ciudad { get; set; } = default!;
        public string Telefono { get; set; } = default!;

        public ICollection<Habitacion> Habitaciones { get; set; } = new List<Habitacion>();
    }
}

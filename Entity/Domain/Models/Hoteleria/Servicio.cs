using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class Servicio : BaseModelGeneric
    {
        public decimal Precio { get; set; }

        public ICollection<ReservaServicio> ReservaServicios { get; set; } = new List<ReservaServicio>();
    }
}

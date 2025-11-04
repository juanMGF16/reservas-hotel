using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class ReservaServicio : BaseModel
    {
        public int ReservaId { get; set; }
        public int ServicioId { get; set; }
        public decimal PrecioUnitarioAplicado { get; set; }
        public int Cantidad { get; set; }

        public Reserva Reserva { get; set; } = default!;
        public Servicio Servicio { get; set; } = default!;
    }
}

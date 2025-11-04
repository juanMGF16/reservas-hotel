using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class HabitacionReserva : BaseModel
    {
        public int ReservaId { get; set; }
        public int HabitacionId { get; set; }
        public decimal PrecioUnitarioAplicado { get; set; }

        public Reserva Reserva { get; set; } = default!;
        public Habitacion Habitacion { get; set; } = default!;
    }
}

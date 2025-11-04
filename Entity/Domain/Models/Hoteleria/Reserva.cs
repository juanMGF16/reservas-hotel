using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class Reserva : BaseModel
    {
        public int ClienteId { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public decimal Total { get; set; }

        public Cliente Cliente { get; set; } = default!;
        public ICollection<HabitacionReserva> HabitacionReservas { get; set; } = new List<HabitacionReserva>();
        public ICollection<ReservaServicio> ReservaServicios { get; set; } = new List<ReservaServicio>();
    }
}

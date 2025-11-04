using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class Habitacion : BaseModel
    {
        public int HotelId { get; set; }
        public string Numero { get; set; } = default!;
        public string Tipo { get; set; } = default!;
        public decimal PrecioBase { get; set; }
        public bool Disponible { get; set; }

        public Hotel Hotel { get; set; } = default!;
        public ICollection<HabitacionReserva> HabitacionReservas { get; set; } = new List<HabitacionReserva>();
    }
}

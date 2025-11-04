using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Default
{
    public class HabitacionDto : BaseDto
    {
        public int HotelId { get; set; }
        public string Numero { get; set; } = default!;
        public string Tipo { get; set; } = default!;
        public decimal PrecioBase { get; set; }
        public bool Disponible { get; set; }

    }
}

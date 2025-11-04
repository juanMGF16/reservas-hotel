using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class HabitacionSelectDto : BaseDto
    {
        public int HotelId { get; set; }
        public string HotelNombre { get; set; } = default!;
        public string Numero { get; set; } = default!;
        public string Tipo { get; set; } = default!;
        public decimal PrecioBase { get; set; }
        public bool Disponible { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

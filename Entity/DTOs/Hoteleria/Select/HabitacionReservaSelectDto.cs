using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class HabitacionReservaSelectDto : BaseDto
    {
        public int ReservaId { get; set; }
        public string ReservaCliente { get; set; }
        public int HabitacionId { get; set; }
        public string NumeroHabitacion  { get; set; }
        public decimal PrecioUnitarioAplicado { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

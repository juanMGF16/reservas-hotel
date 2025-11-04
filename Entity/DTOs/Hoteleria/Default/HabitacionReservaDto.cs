using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Default
{
    public class HabitacionReservaDto : BaseDto
    {
        public int ReservaId { get; set; }
        public int HabitacionId { get; set; }
        public decimal PrecioUnitarioAplicado { get; set; }

    }
}

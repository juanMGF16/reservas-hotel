using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Default
{
    public class ReservaServicioDto : BaseDto
    {
        public int ReservaId { get; set; }
        public int ServicioId { get; set; }
        public decimal PrecioUnitarioAplicado { get; set; }
        public int Cantidad { get; set; }

    }
}

using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class ReservaServicioSelectDto : BaseDto
    {
        public int ReservaId { get; set; }
        public string ReservaClienteNombre { get; set; }
        public int ServicioId { get; set; }
        public string ServicioNombre { get; set; }
        public decimal PrecioUnitarioAplicado { get; set; }
        public int Cantidad { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
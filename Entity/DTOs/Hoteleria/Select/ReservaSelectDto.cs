using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class ReservaSelectDto : BaseDto
    {
        public int ClienteId { get; set; }
        public string NombreCliente { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public decimal Total { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class HotelSelectDto
    {
        public string Nombre { get; set; } = default!;
        public string Direccion { get; set; } = default!;
        public string Ciudad { get; set; } = default!;
        public string Telefono { get; set; } = default!;
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

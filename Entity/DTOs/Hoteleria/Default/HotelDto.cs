using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Default
{
    public class HotelDto : BaseGenericDto
    {
        public string Nombre { get; set; } = default!;
        public string Direccion { get; set; } = default!;
        public string Ciudad { get; set; } = default!;
        public string Telefono { get; set; } = default!;

    }
}

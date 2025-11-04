using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class ServicioSelectDto : BaseGenericDto
    {
        public decimal Precio { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; } 
    }
}
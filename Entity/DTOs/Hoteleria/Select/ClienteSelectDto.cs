using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class ClienteSelectDto : BaseDto
    {
        public int PersonaId { get; set; }
        public string PersonaNombre { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

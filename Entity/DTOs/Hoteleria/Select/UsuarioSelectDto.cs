using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class UsuarioSelectDto : BaseDto
    {
        public int PersonaId { get; set; }
        public string PersonaNombre { get; set; } = default!;
        public int HotelId { get; set; }
        public string HotelNombre { get; set; }
        public string UserName { get; set; } = default!;
        public string Password { get; set; } = default!;
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

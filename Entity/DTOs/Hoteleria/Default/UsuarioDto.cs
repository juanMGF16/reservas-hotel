using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Default
{
    public class UsuarioDto : BaseDto
    {
        public int PersonaId { get; set; }
        public string UserName { get; set; } = default!;
        public string Password { get; set; } = default!;

    }
}

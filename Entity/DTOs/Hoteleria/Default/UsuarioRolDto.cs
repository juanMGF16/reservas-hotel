using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Default
{
    public class UsuarioRolDto : BaseDto
    {
        public int UsuarioId { get; set; }
        public int RolId { get; set; }
 
    }
}

using Entity.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Hoteleria.Select
{
    public class UsuarioRolSelectDto : BaseDto
    {
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; }
        public int RolId { get; set; }
        public string RolNombre { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

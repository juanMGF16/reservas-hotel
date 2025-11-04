using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class UsuarioRol : BaseModel
    {
        public int UsuarioId { get; set; }
        public int RolId { get; set; }

        public Usuario Usuario { get; set; } = default!;
        public Rol Rol { get; set; } = default!;
    }
}

using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class Usuario : BaseModel
    {
        public int PersonaId { get; set; }
        public string UserName { get; set; } = default!;
        public string Password { get; set; } = default!;
        public int? HotelId { get; set; }
        public Hotel? Hotel { get; set; }

        public Persona Persona { get; set; } = default!;
        public ICollection<UsuarioRol> UsuarioRoles { get; set; } = new List<UsuarioRol>();
    }
}

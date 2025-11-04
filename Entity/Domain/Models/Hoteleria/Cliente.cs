using Entity.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Domain.Models.Hoteleria
{
    public class Cliente : BaseModel
    {
        public int PersonaId { get; set; }

        public Persona Persona { get; set; } = default!;
    }
}

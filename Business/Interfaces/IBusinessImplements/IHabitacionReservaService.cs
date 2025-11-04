using Business.Interfaces.BusinessBasic;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces.IBusinessImplements
{
    public interface IHabitacionReservaService : IBusiness<HabitacionReservaSelectDto, HabitacionReservaDto>
    {
    }
}

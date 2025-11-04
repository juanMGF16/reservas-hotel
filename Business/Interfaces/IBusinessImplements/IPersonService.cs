using Business.Interfaces.BusinessBasic;
using Entity.DTOs.Default;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Entity.DTOs.Select;

namespace Business.Interfaces.IBusinessImplements
{
    public interface IPersonService : IBusiness<PersonaSelectDto,PersonaDto>
    {
    }
}

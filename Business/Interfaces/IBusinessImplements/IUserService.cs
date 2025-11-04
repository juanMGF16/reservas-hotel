using Business.Interfaces.BusinessBasic;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;

namespace Business.Interfaces.IBusinessImplements
{
    public interface IUserService : IBusiness<UsuarioSelectDto,UsuarioDto>
    {
        Task<UsuarioDto> CreateAsyncUser(UsuarioDto dto); 
    }
}

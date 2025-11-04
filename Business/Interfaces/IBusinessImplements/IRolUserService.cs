using Business.Interfaces.BusinessBasic;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Default;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Entity.DTOs.Select;

namespace Business.Interfaces.IBusinessImplements
{
    public interface IRolUserService : IBusiness<UsuarioRolSelectDto, UsuarioRolDto>
    {

        Task<IEnumerable<string>> GetAllRolUser(int idUser);
        Task<UsuarioRolDto> AsignateUserRTo(int userId);
    }
}

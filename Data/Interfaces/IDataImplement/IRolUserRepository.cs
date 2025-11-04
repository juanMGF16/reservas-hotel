using Data.Interfaces.DataBasic;
using Entity.Domain.Models.Hoteleria;

namespace Data.Interfaces.IDataImplement
{
    public interface IRolUserRepository : IData<UsuarioRol>
    {
        Task<IEnumerable<string>> GetJoinRolesAsync(int userId);
        Task<UsuarioRol> AsignateUserRol(int userId);
        Task<IEnumerable<string>> GetRolesUserAsync(int userId);

    }
}

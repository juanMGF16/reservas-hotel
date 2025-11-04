using Data.Interfaces.DataBasic;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Auth;

namespace Data.Interfaces.IDataImplement
{
    public interface IUserRepository: IData<Usuario> 
    {
        Task<bool> ExistsByDocumentAsync(string identification);
        Task<Usuario> LoginUser(LoginUserDto loginDto);
    }
}

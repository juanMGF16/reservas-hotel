using Entity.DTOs.Auth;
using Entity.DTOs.Default;
using Entity.DTOs.Hoteleria.Default;

namespace Business.Interfaces.IBusinessImplements.Auth
{
    public interface IAuthService
    {
        Task<UsuarioDto> RegisterAsync(RegisterUserDto dto);
    }
}

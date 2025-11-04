using AutoMapper;
using Business.Interfaces.IBusinessImplements;
using Business.Repository;
using Data.Interfaces.IDataImplement;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Default;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Entity.DTOs.Select;
using Helpers.Business.Business.Helpers.Validation;
using Helpers.Initialize;
using Microsoft.Extensions.Logging;
using Telegram.Bot.Types;
using Utilities.Exceptions;

namespace Business.Services
{
    public class RolUserService : BusinessBasic<UsuarioRolSelectDto, UsuarioRolDto, UsuarioRol>, IRolUserService
    {

        private readonly IRolUserRepository _dataRolUser;

        private readonly ILogger<RolUserService> _logger;

        public RolUserService(IRolUserRepository data, ILogger<RolUserService> logger, IMapper mapper) : base(data, mapper)
        {
            _dataRolUser = data;
            _logger = logger;

        }

        public async Task<UsuarioRolDto> AsignateUserRTo(int id)
        {
            try
            {
                var entity = await _dataRolUser.AsignateUserRol(id);
                InitializeLogical.InitializeLogicalState(entity); // Inicializa estado lógico (is_deleted = false)
                                                                  // Inicializa estado lógico (is_deleted = false)

                return _mapper.Map<UsuarioRolDto>(entity); 
            }
            catch (Exception ex)
            {
                throw new BusinessException("Error al asignar el rol al usuario.", ex);
            }
        }


        public override async Task<IEnumerable<UsuarioRolSelectDto>> GetAllAsync()
        {
            try
            {
                var entity = await _dataRolUser.GetAllAsync();
                return _mapper.Map<IEnumerable<UsuarioRolSelectDto>>(entity);
            }
            catch (Exception ex)
            {
                throw new BusinessException("Error al obtener todos los registros.", ex);
            }
           
        }

        public  async Task<IEnumerable<string>> GetAllRolUser(int idUser)
        {

            var entity = await _dataRolUser.GetJoinRolesAsync(idUser);
            return entity;
        }

        public async Task<UsuarioRolSelectDto?> GetByIdJoin(int id)
        {
            try
            {
                BusinessValidationHelper.ThrowIfZeroOrLess(id, "El ID debe ser mayor que cero.");

                var entity = await _dataRolUser.GetByIdAsync(id);
                return entity == null ? default : _mapper.Map<UsuarioRolSelectDto>(entity);
            }
            catch (Exception ex)
            {
                throw new BusinessException($"Error al obtener el registro con ID {id}.", ex);
            }
            
        }

    }
}

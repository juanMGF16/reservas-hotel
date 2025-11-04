using Business.Interfaces.IBusinessImplements;
using Entity.Domain.Enums;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Web.Controllers.ControllersBase.Web.Controllers.BaseController;

namespace Web.Controllers.Implements
{
    public class ClienteController : BaseController<ClienteSelectDto, ClienteDto, IClienteService>
    {
        private readonly ILogger<ClienteController> _logger;
        public ClienteController(IClienteService service, ILogger<ClienteController> logger) : base(service, logger)
        {
        }

        protected override async Task<IEnumerable<ClienteSelectDto>> GetAllAsync(GetAllType g)
        {
            //=> _service.GetAllAsync();
            var cliente = await _service.GetAllAsync(g);
            if (cliente is null) return null;


            return cliente;

        }


        protected override Task<ClienteSelectDto?> GetByIdAsync(int id) => _service.GetByIdAsync(id);

        protected override Task AddAsync(ClienteDto dto) => _service.CreateAsync(dto);
        protected override Task<bool> UpdateAsync(int id, ClienteDto dto) => _service.UpdateAsync(dto);

        protected override async Task<bool> DeleteAsync(int id, DeleteType deleteType)
        {
            var rol = await _service.GetByIdAsync(id);
            if (rol is null) return false;

            await _service.DeleteAsync(id, deleteType);
            return true;
        }

        protected override Task<bool> RestaureAsync(int id) => _service.RestoreLogical(id);




        //public Task<IActionResult> RestaureAsync(int id)=> _service.RestoreLogical(id);
    }
}

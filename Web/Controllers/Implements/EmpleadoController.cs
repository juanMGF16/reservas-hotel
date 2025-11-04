using Business.Interfaces.IBusinessImplements;
using Entity.Domain.Enums;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Web.Controllers.ControllersBase.Web.Controllers.BaseController;

namespace Web.Controllers.Implements
{
    public class EmpleadoController : BaseController<EmpleadoSelectDto, EmpleadoDto, IEmpleadoService>
    {
        private readonly ILogger<EmpleadoController> _logger;
        public EmpleadoController(IEmpleadoService service, ILogger<EmpleadoController> logger) : base(service, logger)
        {
        }

        protected override async Task<IEnumerable<EmpleadoSelectDto>> GetAllAsync(GetAllType g)
        {
            //=> _service.GetAllAsync();
            var empleado = await _service.GetAllAsync(g);
            if (empleado is null) return null;


            return empleado;

        }


        protected override Task<EmpleadoSelectDto?> GetByIdAsync(int id) => _service.GetByIdAsync(id);

        protected override Task AddAsync(EmpleadoDto dto) => _service.CreateAsync(dto);
        protected override Task<bool> UpdateAsync(int id, EmpleadoDto dto) => _service.UpdateAsync(dto);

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

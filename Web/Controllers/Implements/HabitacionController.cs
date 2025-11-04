using Business.Interfaces.IBusinessImplements;
using Entity.Domain.Enums;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Web.Controllers.ControllersBase.Web.Controllers.BaseController;

namespace Web.Controllers.Implements
{
    public class HabitacionController : BaseController<HabitacionSelectDto, HabitacionDto, IHabitacionService>
    {
        private readonly ILogger<EmpleadoController> _logger;
        public HabitacionController(IHabitacionService service, ILogger<HabitacionController> logger) : base(service, logger)
        {
        }

        protected override async Task<IEnumerable<HabitacionSelectDto>> GetAllAsync(GetAllType g)
        {
            //=> _service.GetAllAsync();
            var habitacion = await _service.GetAllAsync(g);
            if (habitacion is null) return null;


            return habitacion;

        }


        protected override Task<HabitacionSelectDto?> GetByIdAsync(int id) => _service.GetByIdAsync(id);

        protected override Task AddAsync(HabitacionDto dto) => _service.CreateAsync(dto);
        protected override Task<bool> UpdateAsync(int id, HabitacionDto dto) => _service.UpdateAsync(dto);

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

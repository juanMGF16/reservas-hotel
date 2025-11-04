using Business.Interfaces.IBusinessImplements;
using Entity.Domain.Enums;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Web.Controllers.ControllersBase.Web.Controllers.BaseController;

namespace Web.Controllers.Implements
{
    public class HabitacionReservaController : BaseController<HabitacionReservaSelectDto, HabitacionReservaDto, IHabitacionReservaService>
    {
        public HabitacionReservaController(IHabitacionReservaService service, ILogger<HabitacionReservaController> logger)
            : base(service, logger) { }

        protected override Task<IEnumerable<HabitacionReservaSelectDto>> GetAllAsync(GetAllType g) => _service.GetAllAsync(g);

        protected override Task<HabitacionReservaSelectDto?> GetByIdAsync(int id) => _service.GetByIdAsync(id);

        protected override Task AddAsync(HabitacionReservaDto dto) => _service.CreateAsync(dto);
        protected override Task<bool> UpdateAsync(int id, HabitacionReservaDto dto) => _service.UpdateAsync(dto);

        protected override async Task<bool> DeleteAsync(int id, DeleteType deleteType)
        {
            var user = await _service.GetByIdAsync(id);
            if (user is null) return false;

            await _service.DeleteAsync(id);
            return true;
        }

        protected override Task<bool> RestaureAsync(int id) => _service.RestoreLogical(id);


    }
}

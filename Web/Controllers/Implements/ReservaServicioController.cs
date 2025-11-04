using Business.Interfaces.IBusinessImplements;
using Entity.Domain.Enums;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Web.Controllers.ControllersBase.Web.Controllers.BaseController;

namespace Web.Controllers.Implements
{
    public class ReservaServicioController : BaseController<ReservaServicioSelectDto, ReservaServicioDto, IReservaServicioSevice>
    {
        public ReservaServicioController(IReservaServicioSevice service, ILogger<ReservaServicioController> logger) : base(service, logger)
        {
        }

        protected override Task<IEnumerable<ReservaServicioSelectDto>> GetAllAsync(GetAllType getAllType) => _service.GetAllAsync(getAllType);
        protected override Task<ReservaServicioSelectDto?> GetByIdAsync(int id) => _service.GetByIdAsync(id);
        protected override Task AddAsync(ReservaServicioDto dto) => _service.CreateAsync(dto);
        protected override Task<bool> UpdateAsync(int id, ReservaServicioDto dto) => _service.UpdateAsync(dto);

        protected override Task<bool> DeleteAsync(int id, DeleteType deleteType) => _service.DeleteAsync(id, deleteType);


        protected override Task<bool> RestaureAsync(int id) => _service.RestoreLogical(id);

    }
}

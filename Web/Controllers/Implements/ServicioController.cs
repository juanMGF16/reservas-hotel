using Business.Interfaces.IBusinessImplements;
using Entity.Domain.Enums;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Web.Controllers.ControllersBase.Web.Controllers.BaseController;

namespace Web.Controllers.Implements
{
    public class ServicioController : BaseController<ServicioSelectDto, ServicioDto, IServicioService>
    {
        public ServicioController(IServicioService service, ILogger<ServicioController> logger) : base(service, logger)
        {
        }

        protected override Task<IEnumerable<ServicioSelectDto>> GetAllAsync(GetAllType getAllType) => _service.GetAllAsync(getAllType);
        protected override Task<ServicioSelectDto?> GetByIdAsync(int id) => _service.GetByIdAsync(id);
        protected override Task AddAsync(ServicioDto dto) => _service.CreateAsync(dto);
        protected override Task<bool> UpdateAsync(int id, ServicioDto dto) => _service.UpdateAsync(dto);

        protected override Task<bool> DeleteAsync(int id, DeleteType deleteType) => _service.DeleteAsync(id, deleteType);


        protected override Task<bool> RestaureAsync(int id) => _service.RestoreLogical(id);

    }
}

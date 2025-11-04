using AutoMapper;
using Business.Interfaces.IBusinessImplements;
using Business.Repository;
using Data.Interfaces.DataBasic;
using Data.Interfaces.IDataImplement;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class EmpleadoService : BusinessBasic<EmpleadoSelectDto, EmpleadoDto, Empleado>, IEmpleadoService
    {
        private readonly ILogger<EmpleadoService> _logger;
        protected readonly IEmpleadoRepository _empleadoRepository;
        public EmpleadoService(IEmpleadoRepository data, IMapper mapper, ILogger<EmpleadoService> logger) : base(data, mapper)
        {
            _empleadoRepository = data;
            _logger = logger;
        }
    }
}

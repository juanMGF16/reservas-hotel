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
    public class ReservaServicioService : BusinessBasic<ReservaServicioSelectDto, ReservaServicioDto, ReservaServicio>, IReservaServicioSevice
    {
        private readonly ILogger<ReservaServicioService> _logger;
        protected readonly IReservaServicioRepository _reservaServicioRepository;
        public ReservaServicioService(IReservaServicioRepository data, IMapper mapper, ILogger<ReservaServicioService> logger) : base(data, mapper)
        {
            _reservaServicioRepository = data;
            _logger = logger;
        }
    }
}

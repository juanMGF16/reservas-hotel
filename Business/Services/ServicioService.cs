using AutoMapper;
using Business.Interfaces.IBusinessImplements;
using Business.Repository;
using Data.Interfaces.DataBasic;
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
    public class ServicioService : BusinessBasic<ServicioSelectDto, ServicioDto, Servicio>, IServicioService
    {
        private readonly ILogger<ServicioService> _logger;
        protected readonly IData<Servicio> Data;
        public ServicioService(IData<Servicio> data, IMapper mapper, ILogger<ServicioService> logger) : base(data, mapper)
        {
            Data = data;
            _logger = logger;
        }
    }
}

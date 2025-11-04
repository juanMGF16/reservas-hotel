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
    public class ReservaService : BusinessBasic<ReservaSelectDto, ReservaDto, Reserva>, IReservaService
    {
        private readonly ILogger<ReservaService> _logger;
        protected readonly IReservaRepository _reservaRepository;
        public ReservaService(IReservaRepository data, IMapper mapper, ILogger<ReservaService> logger) : base(data, mapper)
        {
            _reservaRepository = data;
            _logger = logger;
        }
    }
}

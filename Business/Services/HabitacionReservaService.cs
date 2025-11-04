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
    public class HabitacionReservaService : BusinessBasic<HabitacionReservaSelectDto, HabitacionReservaDto, HabitacionReserva>, IHabitacionReservaService
    {
        private readonly ILogger<HabitacionReservaService> _logger;
        protected readonly IHabitacionReservaRepository _habitacionReservaRepository;
        public HabitacionReservaService(IHabitacionReservaRepository data, IMapper mapper, ILogger<HabitacionReservaService> logger) : base(data, mapper)
        {
            _habitacionReservaRepository = data;
            _logger = logger;
        }
    }
}

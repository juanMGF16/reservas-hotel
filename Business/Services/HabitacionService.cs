using AutoMapper;
using Business.Interfaces.IBusinessImplements;
using Business.Repository;
using Data.Interfaces.DataBasic;
using Data.Interfaces.IDataImplement;
using Data.Services;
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
    public class HabitacionService : BusinessBasic<HabitacionSelectDto, HabitacionDto, Habitacion>, IHabitacionService
    {
        private readonly ILogger<HabitacionService> _logger;
        protected readonly IHabitacionRepository _habitacionRepository;
        public HabitacionService(IHabitacionRepository data, IMapper mapper, ILogger<HabitacionService> logger) : base(data, mapper)
        {
            _habitacionRepository = data;
            _logger = logger;
        }
    }
}

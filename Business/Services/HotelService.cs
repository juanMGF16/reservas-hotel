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
    public class HotelService : BusinessBasic<HotelSelectDto, HotelDto, Hotel>, IHotelService
    {
        private readonly ILogger<HotelService> _logger;
        protected readonly IData<Hotel> Data;
        public HotelService(IData<Hotel> data, IMapper mapper, ILogger<HotelService> logger) : base(data, mapper)
        {
            Data = data;
            _logger = logger;
        }
    }
}

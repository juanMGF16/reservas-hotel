using AutoMapper;
using Business.Interfaces.IBusinessImplements;
using Business.Repository;
using Data.Interfaces.DataBasic;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Default;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Entity.DTOs.Select;
using Microsoft.Extensions.Logging;
using Utilities.Exceptions;

namespace Business.Services
{
    public class PersonService : BusinessBasic<PersonaSelectDto,PersonaDto, Persona>, IPersonService
    {
        private readonly ILogger<PersonService> _logger;
        protected readonly IData<Persona> Data;
        public PersonService(IData<Persona> data, IMapper mapper, ILogger<PersonService> logger) : base(data, mapper)
        {
            Data = data;
            _logger = logger;
        }

    }
}

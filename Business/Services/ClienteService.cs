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
using Utilities.Exceptions;

namespace Business.Services
{
    public class ClienteService : BusinessBasic<ClienteSelectDto, ClienteDto, Cliente>, IClienteService
    {
        private readonly ILogger<ClienteService> _logger;
        protected readonly IClienteRepository _clienteRepository;
        public ClienteService(IClienteRepository data, IMapper mapper, ILogger<ClienteService> logger) : base(data, mapper)
        {
            _clienteRepository = data;
            _logger = logger;
        }

        public override async Task<IEnumerable<ClienteSelectDto>> GetAllAsync()
        {
            try
            {
                var entity = await _clienteRepository.GetAllAsync();
                return _mapper.Map<IEnumerable<ClienteSelectDto>>(entity);
            }
            catch (Exception ex)
            {
                throw new BusinessException("Error al obtener todos los registros.", ex);
            }

        }
    }
}

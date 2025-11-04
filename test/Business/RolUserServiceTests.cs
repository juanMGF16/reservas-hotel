using AutoMapper;
using Business.Services;
using Data.Interfaces.IDataImplement;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Default;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using Entity.DTOs.Select;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Utilities.Exceptions;

namespace test.Business
{
    public class UsuarioRolServiceTests
    {
        private readonly Mock<IRolUserRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<RolUserService>> _mockLogger;
        private readonly RolUserService _service;

        public UsuarioRolServiceTests()
        {
            _mockRepository = new Mock<IRolUserRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<RolUserService>>();

            _service = new RolUserService(
                _mockRepository.Object,
                _mockLogger.Object,
                _mockMapper.Object
            );
        }

        [Fact]
        public async Task AsignateUserRTo_ShouldReturnMappedDto_WhenSuccess()
        {
            var entity = new UsuarioRol { Id = 1, RolId = 2, UsuarioId = 5 };
            var dto = new UsuarioRolDto { Id = 1, RolId = 2, UsuarioId = 5 };

            _mockRepository.Setup(r => r.AsignateUserRol(5)).ReturnsAsync(entity);
            _mockMapper.Setup(m => m.Map<UsuarioRolDto>(entity)).Returns(dto);

            var result = await _service.AsignateUserRTo(5);

            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.RolId.Should().Be(2);
            result.UsuarioId.Should().Be(5);
        }

        [Fact]
        public async Task AsignateUserRTo_ShouldThrowBusinessException_WhenRepositoryFails()
        {
            _mockRepository.Setup(r => r.AsignateUserRol(It.IsAny<int>()))
                           .ThrowsAsync(new Exception("DB error"));

            Func<Task> act = async () => await _service.AsignateUserRTo(1);

            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("*Error al asignar el rol al usuario*");
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnMappedDtos()
        {
            var entities = new List<UsuarioRol>
            {
                new UsuarioRol { Id = 1, RolId = 2, UsuarioId = 10 },
                new UsuarioRol { Id = 2, RolId = 3, UsuarioId = 11 }
            };

            var dtos = new List<UsuarioRolSelectDto>
            {
                new UsuarioRolSelectDto { Id = 1, RolId = 2, UsuarioId = 10 },
                new UsuarioRolSelectDto { Id = 2, RolId = 3, UsuarioId = 11 }
            };

            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(entities);
            _mockMapper.Setup(m => m.Map<IEnumerable<UsuarioRolSelectDto>>(entities)).Returns(dtos);

            var result = await _service.GetAllAsync();

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().BeEquivalentTo(dtos);
        }

        [Fact]
        public async Task GetAllAsync_ShouldThrowBusinessException_WhenRepositoryFails()
        {
            _mockRepository.Setup(r => r.GetAllAsync()).ThrowsAsync(new Exception("DB error"));

            Func<Task> act = async () => await _service.GetAllAsync();

            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("*Error al obtener todos los registros*");
        }

        [Fact]
        public async Task GetAllRolUser_ShouldReturnRoleNames()
        {
            var roles = new List<string> { "Admin", "Cliente" };
            _mockRepository.Setup(r => r.GetJoinRolesAsync(10)).ReturnsAsync(roles);

            var result = await _service.GetAllRolUser(10);

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().Contain("Admin");
        }

        [Fact]
        public async Task GetByIdJoin_ShouldReturnMappedDto_WhenEntityExists()
        {
            var entity = new UsuarioRol { Id = 5, RolId = 3, UsuarioId = 12 };
            var dto = new UsuarioRolSelectDto { Id = 5, RolId = 3, UsuarioId = 12 };

            _mockRepository.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(entity);
            _mockMapper.Setup(m => m.Map<UsuarioRolSelectDto>(entity)).Returns(dto);

            var result = await _service.GetByIdJoin(5);

            result.Should().NotBeNull();
            result.Id.Should().Be(5);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetByIdJoin_ShouldThrow_WhenIdInvalid(int invalidId)
        {
            Func<Task> act = async () => await _service.GetByIdJoin(invalidId);

            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage($"*Error al obtener el registro con ID {invalidId}*");
        }

        [Fact]
        public async Task GetByIdJoin_ShouldThrowBusinessException_WhenRepositoryFails()
        {
            _mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                           .ThrowsAsync(new Exception("DB error"));

            Func<Task> act = async () => await _service.GetByIdJoin(5);

            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("*Error al obtener el registro con ID 5*");
        }
    }
}

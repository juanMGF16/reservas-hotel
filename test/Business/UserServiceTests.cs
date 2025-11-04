using AutoMapper;
using Business.Interfaces.IBusinessImplements;
using Business.Services;
using Data.Interfaces.IDataImplement;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Default;
using Entity.DTOs.Hoteleria.Default;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Utilities.Exceptions;

namespace test.Business
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _mockUserRepo;
        private readonly Mock<IRolUserService> _mockUsuarioRolService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<UserService>> _mockLogger;
        private readonly UserService _service;

        public UserServiceTests()
        {
            _mockUserRepo = new Mock<IUserRepository>();
            _mockUsuarioRolService = new Mock<IRolUserService>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<UserService>>();

            _service = new UserService(
                _mockUserRepo.Object,
                _mockLogger.Object,
                _mockMapper.Object,
                _mockUsuarioRolService.Object
            );
        }

        [Fact]
        public async Task CreateAsyncUser_ShouldReturnMappedDto_WhenSuccess()
        {
            var dto = new UsuarioDto { Id = 1, UserName = "juan" };
            var userEntity = new Usuario { Id = 1, UserName = "juan" };

            _mockMapper.Setup(m => m.Map<Usuario>(dto)).Returns(userEntity);
            _mockUserRepo.Setup(r => r.CreateAsync(userEntity)).ReturnsAsync(userEntity);
            _mockMapper.Setup(m => m.Map<UsuarioDto>(userEntity)).Returns(dto);

            var result = await _service.CreateAsyncUser(dto);

            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.UserName.Should().Be("juan");

            _mockUsuarioRolService.Verify(s => s.AsignateUserRTo(userEntity.Id), Times.Once);
        }

        [Fact]
        public async Task CreateAsyncUser_ShouldThrow_WhenDtoIsNull()
        {
            Func<Task> act = async () => await _service.CreateAsyncUser(null!);

            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("*El DTO no puede ser nulo*");
        }

        [Fact]
        public async Task CreateAsyncUser_ShouldThrowBusinessException_WhenRepositoryFails()
        {
            var dto = new UsuarioDto { Id = 1, UserName = "juan" };
            var userEntity = new Usuario { Id = 1, UserName = "juan" };

            _mockMapper.Setup(m => m.Map<Usuario>(dto)).Returns(userEntity);
            _mockUserRepo.Setup(r => r.CreateAsync(It.IsAny<Usuario>()))
                         .ThrowsAsync(new Exception("DB error"));

            Func<Task> act = async () => await _service.CreateAsyncUser(dto);

            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("*Error al crear el registro*");
        }

        [Fact]
        public async Task UpdateAsyncUser_ShouldReturnTrue_WhenUpdateSucceeds()
        {
            var dto = new UsuarioDto { Id = 1, UserName = "juan" };
            var entity = new Usuario { Id = 1, UserName = "juan" };

            _mockMapper.Setup(m => m.Map<Usuario>(dto)).Returns(entity);
            _mockUserRepo.Setup(r => r.UpdateAsync(entity)).ReturnsAsync(true);

            var result = await _service.UpdateAsyncUser(dto);

            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateAsyncUser_ShouldThrow_WhenDtoIsNull()
        {
            Func<Task> act = async () => await _service.UpdateAsyncUser(null!);

            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("*El DTO no puede ser nulo*");
        }

        [Fact]
        public async Task UpdateAsyncUser_ShouldReturnFalse_WhenRepositoryFails()
        {
            var dto = new UsuarioDto { Id = 1, UserName = "juan" };
            var entity = new Usuario { Id = 1, UserName = "juan" };

            _mockMapper.Setup(m => m.Map<Usuario>(dto)).Returns(entity);
            _mockUserRepo.Setup(r => r.UpdateAsync(entity)).ReturnsAsync(false);

            var result = await _service.UpdateAsyncUser(dto);

            result.Should().BeFalse();
        }
    }
}

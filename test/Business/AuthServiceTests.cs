using AutoMapper;
using Business.Services.Auth;
using Data.Interfaces.IDataImplement;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Auth;
using Entity.DTOs.Hoteleria.Default;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Utilities.Exceptions;

namespace test.Business.Auth
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _mockUserRepo;
        private readonly Mock<IRolUserRepository> _mockRolUserRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<AuthService>> _mockLogger;
        private readonly AuthService _service;

        public AuthServiceTests()
        {
            _mockUserRepo = new Mock<IUserRepository>();
            _mockRolUserRepo = new Mock<IRolUserRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<AuthService>>();

            _service = new AuthService(
                _mockUserRepo.Object,
                _mockLogger.Object,
                _mockRolUserRepo.Object,
                _mockMapper.Object
            );
        }

        [Fact]
        public async Task RegisterAsync_ShouldRegisterUserSuccessfully()
        {
            var dto = new RegisterUserDto
            {
                NombreCompleto = "Juan",
                DocumentoIdentidad = "1234",
                Telefono = "3000000000",
                Email = "juan@mail.com",
                UserName = "juan",
                Password = "Strong123!",
                ConfirmPassword = "Strong123!"
            };

            var persona = new Persona { Id = 1, DocumentoIdentidad = dto.DocumentoIdentidad };
            var usuario = new Usuario { Id = 1, UserName = dto.UserName, Password = dto.Password, Persona = persona };

            _mockUserRepo.Setup(r => r.ExistsByDocumentAsync(dto.DocumentoIdentidad)).ReturnsAsync(false);
            _mockMapper.Setup(m => m.Map<Persona>(dto)).Returns(persona);
            _mockMapper.Setup(m => m.Map<Usuario>(dto)).Returns(usuario);
            _mockUserRepo.Setup(r => r.CreateAsync(usuario)).ReturnsAsync(usuario);
            _mockUserRepo.Setup(r => r.GetByIdAsync(usuario.Id)).ReturnsAsync(usuario);
            _mockRolUserRepo.Setup(r => r.AsignateUserRol(It.IsAny<int>())).ReturnsAsync(new UsuarioRol());
            _mockMapper.Setup(m => m.Map<UsuarioDto>(usuario)).Returns(new UsuarioDto { Id = 1, UserName = dto.UserName });

            var result = await _service.RegisterAsync(dto);

            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.UserName.Should().Be(dto.UserName);
        }

        [Fact]
        public async Task RegisterAsync_ShouldThrow_WhenPasswordsDoNotMatch()
        {
            var dto = new RegisterUserDto
            {
                Password = "abc",
                ConfirmPassword = "xyz"
            };

            Func<Task> act = async () => await _service.RegisterAsync(dto);

            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("*Las contraseñas no coinciden*");
        }

        [Fact]
        public async Task RegisterAsync_ShouldThrow_WhenDocumentAlreadyExists()
        {
            var dto = new RegisterUserDto
            {
                DocumentoIdentidad = "9999",
                Password = "Strong123!",
                ConfirmPassword = "Strong123!"
            };

            _mockUserRepo.Setup(r => r.ExistsByDocumentAsync(dto.DocumentoIdentidad)).ReturnsAsync(true);

            Func<Task> act = async () => await _service.RegisterAsync(dto);

            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("*Ya existe una persona con este numero de identificacion*");
        }

        [Fact]
        public async Task RegisterAsync_ShouldThrow_WhenUserNotRetrievedAfterCreation()
        {
            var dto = new RegisterUserDto
            {
                DocumentoIdentidad = "1111",
                Password = "Strong123!",
                ConfirmPassword = "Strong123!"
            };

            var persona = new Persona { Id = 1, DocumentoIdentidad = "1111" };
            var usuario = new Usuario { Id = 1, Password = dto.Password, Persona = persona };

            _mockUserRepo.Setup(r => r.ExistsByDocumentAsync(dto.DocumentoIdentidad)).ReturnsAsync(false);
            _mockMapper.Setup(m => m.Map<Persona>(dto)).Returns(persona);
            _mockMapper.Setup(m => m.Map<Usuario>(dto)).Returns(usuario);
            _mockUserRepo.Setup(r => r.CreateAsync(usuario)).ReturnsAsync(usuario);
            _mockUserRepo.Setup(r => r.GetByIdAsync(usuario.Id)).ReturnsAsync((Usuario?)null);

            Func<Task> act = async () => await _service.RegisterAsync(dto);

            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("*no pudo ser recuperado tras la creación*");
        }
    }
}

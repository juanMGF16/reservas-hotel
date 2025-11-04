using Data.Services;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Auth;
using Entity.Infrastructure.Contexts;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace test.Data
{
    public class UserRepositoryTests
    {
        private readonly ApplicationDbContext _context;
        private readonly UserRepository _repository;

        public UserRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new UserRepository(_context);

            // personas base
            var persona1 = new Persona { Id = 1, NombreCompleto = "Juan", DocumentoIdentidad = "1001", Telefono = "111", Email = "juan@mail.com" };
            var persona2 = new Persona { Id = 2, NombreCompleto = "Ana", DocumentoIdentidad = "1002", Telefono = "222", Email = "ana@mail.com" };

            // usuarios base
            var user1 = new Usuario { Id = 1, PersonaId = 1, UserName = "juan", Password = "12345", IsDeleted = false };
            var user2 = new Usuario { Id = 2, PersonaId = 2, UserName = "ana", Password = "54321", IsDeleted = true };

            _context.Personas.AddRange(persona1, persona2);
            _context.Usuarios.AddRange(user1, user2);
            _context.SaveChanges();
        }

        // ==================================
        // TEST: ExistsByDocumentAsync
        // ==================================
        [Fact]
        public async Task ExistsByDocumentAsync_ShouldReturnTrue_WhenPersonaDocumentExists()
        {
            var result = await _repository.ExistsByDocumentAsync("1001");
            result.Should().BeTrue();
        }

        [Fact]
        public async Task ExistsByDocumentAsync_ShouldReturnFalse_WhenDocumentDoesNotExist()
        {
            var result = await _repository.ExistsByDocumentAsync("9999");
            result.Should().BeFalse();
        }

        // ==================================
        // TEST: LoginUser
        // ==================================
        [Fact]
        public async Task LoginUser_ShouldReturnUser_WhenCredentialsAreValid()
        {
            var loginDto = new LoginUserDto
            {
                Username = "juan",
                Password = "12345"
            };

            var result = await _repository.LoginUser(loginDto);

            result.Should().NotBeNull();
            result!.UserName.Should().Be(loginDto.Username);
        }

        [Fact]
        public async Task LoginUser_ShouldThrow_WhenCredentialsInvalid()
        {
            var loginDto = new LoginUserDto
            {
                Username = "juan",
                Password = "wrongpass"
            };

            Func<Task> act = async () => await _repository.LoginUser(loginDto);

            await act.Should().ThrowAsync<UnauthorizedAccessException>()
                .WithMessage("Credenciales inválidas");
        }
    }
}

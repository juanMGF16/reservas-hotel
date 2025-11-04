using Data.Services;
using Entity.Domain.Models.Hoteleria;
using Entity.Infrastructure.Contexts;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace test.Data
{
    public class UsuarioRolRepositoryTests
    {
        private readonly ApplicationDbContext _context;
        private readonly RolUserRepository _repository;

        public UsuarioRolRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new RolUserRepository(_context);

            var persona1 = new Persona { Id = 1, NombreCompleto = "Admin", DocumentoIdentidad = "1", Telefono = "1", Email = "admin@mail.com" };
            var persona2 = new Persona { Id = 2, NombreCompleto = "Cliente", DocumentoIdentidad = "2", Telefono = "2", Email = "client@mail.com" };

            var rol1 = new Rol { Id = 1, Name = "Admin", Description = "Administrador" };
            var rol2 = new Rol { Id = 2, Name = "Cliente", Description = "Cliente" };

            var usuario1 = new Usuario { Id = 1, PersonaId = 1, UserName = "admin", Password = "pass" };
            var usuario2 = new Usuario { Id = 2, PersonaId = 2, UserName = "client", Password = "pass" };

            _context.Personas.AddRange(persona1, persona2);
            _context.Roles.AddRange(rol1, rol2);
            _context.Usuarios.AddRange(usuario1, usuario2);

            _context.UsuarioRoles.AddRange(
                new UsuarioRol { Id = 1, RolId = 1, UsuarioId = 1, IsDeleted = false },
                new UsuarioRol { Id = 2, RolId = 2, UsuarioId = 2, IsDeleted = true },
                new UsuarioRol { Id = 3, RolId = 1, UsuarioId = 2, IsDeleted = false }
            );

            _context.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnActiveUsuarioRoles_WithIncludes()
        {
            var result = await _repository.GetAllAsync();

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.All(r => !r.IsDeleted).Should().BeTrue();

            result.First().Rol.Should().NotBeNull();
            result.First().Usuario.Should().NotBeNull();
        }

        [Fact]
        public async Task GetDeletes_ShouldReturnDeletedUsuarioRoles_WithIncludes()
        {
            var result = await _repository.GetDeletes();

            result.Should().ContainSingle(r => r.IsDeleted);
            result.First().Rol.Should().NotBeNull();
            result.First().Usuario.Should().NotBeNull();
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnEntity_WhenExists()
        {
            var result = await _repository.GetByIdAsync(3);

            result.Should().NotBeNull();
            result!.Rol.Should().NotBeNull();
            result.Usuario.Should().NotBeNull();
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
        {
            var result = await _repository.GetByIdAsync(999);
            result.Should().BeNull();
        }
    }
}

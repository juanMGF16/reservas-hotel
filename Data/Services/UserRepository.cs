using Data.Interfaces.IDataImplement;
using Data.Repositoy;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Auth;
using Entity.DTOs.Default;
using Entity.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Utilities.Custom;

namespace Data.Services
{
    public class UserRepository: DataGeneric<Usuario>, IUserRepository
    {

        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _context.Set<Usuario>()
                      .Include(u => u.Persona)
                      .Where(u => u.Id == id)
                      .FirstOrDefaultAsync(u => u.IsDeleted == false);

        }

        public override async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _context.Set<Usuario>()
                        .Include(u => u.Persona)
                        .Where(u => u.IsDeleted == false)
                        .ToListAsync();
        }

        public async Task<bool> ExistsByDocumentAsync(string identification)
        {
            return await _dbSet.AnyAsync(u => u.Persona.DocumentoIdentidad == identification);
        }

        public async Task<Usuario> LoginUser(LoginUserDto loginDto)
        {
            bool suceeded = false;

            var user = await _dbSet
                .FirstOrDefaultAsync(u =>
                            u.UserName == loginDto.Username &&
                            u.Password == loginDto.Password);

            suceeded = user != null ? true : throw new UnauthorizedAccessException("Credenciales inválidas");

            return user;
        }
    }
}

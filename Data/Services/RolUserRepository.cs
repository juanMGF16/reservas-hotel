using Data.Interfaces.IDataImplement;
using Data.Repositoy;
using Entity.Domain.Models.Hoteleria;
using Entity.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Data.Services
{
    public class RolUserRepository : DataGeneric<UsuarioRol>, IRolUserRepository
    {
        public RolUserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<UsuarioRol> AsignateUserRol(int userId)
        {
            var rolUser = new UsuarioRol
            {
                UsuarioId = userId,
                RolId = 2,
                Active = true,
                IsDeleted = false
            };

            _dbSet.Add(rolUser);
            await _context.SaveChangesAsync();

            return rolUser;
        }


        public override async Task<IEnumerable<UsuarioRol>> GetAllAsync()
        {
            return await _context.Set<UsuarioRol>()
                        .Include(u => u.Rol)
                        .Include(u => u.Usuario)
                            .Include(u => u.Usuario.Persona)
                        .Where(u => u.IsDeleted == false)
                        .ToListAsync();
        }

        public override async Task<IEnumerable<UsuarioRol>> GetDeletes()
        {
            return await _context.Set<UsuarioRol>()
                        .Include(u => u.Rol)
                        .Include(u => u.Usuario)
                        .Where(u => u.IsDeleted == true)
                        .ToListAsync();
        }


        public override async Task<UsuarioRol?> GetByIdAsync(int id)
        {
            return await _context.Set<UsuarioRol>()
                      .Include(u => u.Rol)
                      .Include(u => u.Usuario)
                            .Include(u => u.Usuario.Persona)
                      .Where(u => u.Id == id)
                      .FirstOrDefaultAsync(u => u.IsDeleted == false);   

        }

        public async Task<IEnumerable<string>> GetRolesUserAsync(int userId)
        {
            var roles = await _dbSet
                    .Where(ru => ru.UsuarioId == userId && !string.IsNullOrWhiteSpace(ru.Rol.Name))
                    .Select(ru => ru.Rol.Name)
                    .Distinct()
                    .ToListAsync();

            return roles;
        }

        public async Task<IEnumerable<string>> GetJoinRolesAsync(int idUser)
        {
            var rolAsignated = await _context.Set<UsuarioRol>()
                               .Include(ru => ru.Rol)
                               .Include(ru => ru.Usuario)
                               .Where(ru => ru.UsuarioId == idUser)
                               .ToListAsync();

            var roles = rolAsignated
                                .Select(ru => ru.Rol.Name)
                                .Where(name => !string.IsNullOrWhiteSpace(name))
                                .Distinct()
                                .ToList();
            return roles;
        }
    }
}

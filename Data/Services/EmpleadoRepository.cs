using Data.Interfaces.IDataImplement;
using Data.Repositoy;
using Entity.Domain.Models.Hoteleria;
using Entity.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Services
{
    public class EmpleadoRepository : DataGeneric<Empleado>, IEmpleadoRepository
    {
        public EmpleadoRepository(ApplicationDbContext context) : base(context)
        {
        }
        public override async Task<Empleado?> GetByIdAsync(int id)
        {
            return await _context.Set<Empleado>()
                      .Include(u => u.Persona)
                      .Where(u => u.Id == id)
                      .FirstOrDefaultAsync(u => u.IsDeleted == false);

        }

        public override async Task<IEnumerable<Empleado>> GetAllAsync()
        {
            return await _context.Set<Empleado>()
                        .Include(u => u.Persona)
                        .Where(u => u.IsDeleted == false)
                        .ToListAsync();
        }
    }
}

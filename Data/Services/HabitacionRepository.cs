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
    public class HabitacionRepository : DataGeneric<Habitacion>, IHabitacionRepository
    {
        public HabitacionRepository(ApplicationDbContext context) : base(context)
        {
        }
        public override async Task<Habitacion?> GetByIdAsync(int id)
        {
            return await _context.Set<Habitacion>()
                      .Include(u => u.Hotel)
                      .Where(u => u.Id == id)
                      .FirstOrDefaultAsync(u => u.IsDeleted == false);

        }

        public override async Task<IEnumerable<Habitacion>> GetAllAsync()
        {
            return await _context.Set<Habitacion>()
                        .Include(u => u.Hotel)
                        .Where(u => u.IsDeleted == false)
                        .ToListAsync();
        }
    }
}

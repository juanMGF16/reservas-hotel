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
    public class ReservaRepository : DataGeneric<Reserva>, IReservaRepository
    {
        public ReservaRepository(ApplicationDbContext context) : base(context)
        {
        }
        public override async Task<Reserva?> GetByIdAsync(int id)
        {
            return await _context.Set<Reserva>()
                      .Include(u => u.Cliente)
                            .Include(u => u.Cliente.Persona)
                      .Where(u => u.Id == id)
                      .FirstOrDefaultAsync(u => u.IsDeleted == false);

        }

        public override async Task<IEnumerable<Reserva>> GetAllAsync()
        {
            return await _context.Set<Reserva>()
                        .Include(u => u.Cliente)
                            .Include(u => u.Cliente.Persona)
                        .Where(u => u.IsDeleted == false)
                        .ToListAsync();
        }
    }
}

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
    public class HabitacionReservaRepository : DataGeneric<HabitacionReserva>, IHabitacionReservaRepository
    {
        public HabitacionReservaRepository(ApplicationDbContext context) : base(context)
        {
        }
        public override async Task<HabitacionReserva?> GetByIdAsync(int id)
        {
            return await _context.Set<HabitacionReserva>()
                      .Include(u => u.Habitacion)
                      .Include(u => u.Reserva)
                           .Include(u => u.Reserva.Cliente.Persona)
                      .Where(u => u.Id == id)
                      .FirstOrDefaultAsync(u => u.IsDeleted == false);

        }

        public override async Task<IEnumerable<HabitacionReserva>> GetAllAsync()
        {
            return await _context.Set<HabitacionReserva>()
                        .Include(u => u.Habitacion)
                        .Include(u => u.Reserva)
                           .Include(u => u.Reserva.Cliente.Persona)
                        .Where(u => u.IsDeleted == false)
                        .ToListAsync();
        }
    }
}

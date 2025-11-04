using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class HabitacionReservaSeeder : IEntityTypeConfiguration<HabitacionReserva>
    {
        public void Configure(EntityTypeBuilder<HabitacionReserva> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new HabitacionReserva
                {
                    Id = 1,
                    ReservaId = 1,
                    HabitacionId = 1,
                    PrecioUnitarioAplicado = 450000,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new HabitacionReserva
                {
                    Id = 2,
                    ReservaId = 1,
                    HabitacionId = 2,
                    PrecioUnitarioAplicado = 280000,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

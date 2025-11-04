using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class ReservaSeeder : IEntityTypeConfiguration<Reserva>
    {
        public void Configure(EntityTypeBuilder<Reserva> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new Reserva
                {
                    Id = 1,
                    ClienteId = 1, // Juan
                    FechaEntrada = new DateTime(2025, 2, 10, 14, 0, 0, DateTimeKind.Utc),
                    FechaSalida = new DateTime(2025, 2, 12, 11, 0, 0, DateTimeKind.Utc),
                    Total = 0, // se calculará luego
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

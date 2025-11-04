using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class ReservaServicioSeeder : IEntityTypeConfiguration<ReservaServicio>
    {
        public void Configure(EntityTypeBuilder<ReservaServicio> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new ReservaServicio
                {
                    Id = 1,
                    ReservaId = 1,
                    ServicioId = 1, // desayuno buffet
                    PrecioUnitarioAplicado = 30000,
                    Cantidad = 2,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new ReservaServicio
                {
                    Id = 2,
                    ReservaId = 1,
                    ServicioId = 2, // spa termal
                    PrecioUnitarioAplicado = 90000,
                    Cantidad = 1,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

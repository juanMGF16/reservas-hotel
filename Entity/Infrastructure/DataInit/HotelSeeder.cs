using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class HotelSeeder : IEntityTypeConfiguration<Hotel>
    {
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new Hotel
                {
                    Id = 1,
                    Name = "Hotel Mirador Mallungo",
                    Description = "Hotel principal con vista a cascada",
                    Ciudad = "Palermo - Huila",
                    Direccion = "Vereda Mallungo km 7",
                    Telefono = "3135552222",
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Hotel
                {
                    Id = 2,
                    Name = "Hotel Cañón del Río",
                    Description = "Hotel secundario junto al río",
                    Ciudad = "Neiva - Huila",
                    Direccion = "Vía al Caguán km 4",
                    Telefono = "3136661111",
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

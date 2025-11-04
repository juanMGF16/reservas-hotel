using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class ServicioSeeder : IEntityTypeConfiguration<Servicio>
    {
        public void Configure(EntityTypeBuilder<Servicio> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new Servicio
                {
                    Id = 1,
                    Name = "Desayuno Buffet",
                    Description = "Desayuno tipo buffet",
                    Precio = 30000,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Servicio
                {
                    Id = 2,
                    Name = "Spa Termal",
                    Description = "Spa y circuito termal",
                    Precio = 90000,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Servicio
                {
                    Id = 3,
                    Name = "Transporte Aeropuerto",
                    Description = "Traslado desde aeropuerto",
                    Precio = 60000,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Servicio
                {
                    Id = 4,
                    Name = "Piscina VIP",
                    Description = "Acceso exclusivo zona VIP",
                    Precio = 25000,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

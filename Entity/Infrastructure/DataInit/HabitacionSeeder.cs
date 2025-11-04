using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class HabitacionSeeder : IEntityTypeConfiguration<Habitacion>
    {
        public void Configure(EntityTypeBuilder<Habitacion> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                // HOTEL 1
                new Habitacion
                {
                    Id = 1,
                    HotelId = 1,
                    Numero = "101",
                    Tipo = "Suite",
                    PrecioBase = 450000,
                    Disponible = true,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Habitacion
                {
                    Id = 2,
                    HotelId = 1,
                    Numero = "102",
                    Tipo = "Doble",
                    PrecioBase = 280000,
                    Disponible = true,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Habitacion
                {
                    Id = 3,
                    HotelId = 1,
                    Numero = "103",
                    Tipo = "Individual",
                    PrecioBase = 180000,
                    Disponible = true,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },

                // HOTEL 2
                new Habitacion
                {
                    Id = 4,
                    HotelId = 2,
                    Numero = "201",
                    Tipo = "Suite",
                    PrecioBase = 500000,
                    Disponible = true,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Habitacion
                {
                    Id = 5,
                    HotelId = 2,
                    Numero = "202",
                    Tipo = "Doble",
                    PrecioBase = 300000,
                    Disponible = true,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Habitacion
                {
                    Id = 6,
                    HotelId = 2,
                    Numero = "203",
                    Tipo = "Individual",
                    PrecioBase = 200000,
                    Disponible = true,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

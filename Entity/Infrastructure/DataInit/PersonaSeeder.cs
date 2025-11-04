using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class PersonaSeeder : IEntityTypeConfiguration<Persona>
    {
        public void Configure(EntityTypeBuilder<Persona> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new Persona
                {
                    Id = 1,
                    NombreCompleto = "Carlos Soto",
                    DocumentoIdentidad = "1001001001",
                    Telefono = "3111111111",
                    Email = "admin@mallungo.com",
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Persona
                {
                    Id = 2,
                    NombreCompleto = "Laura Fernández",
                    DocumentoIdentidad = "2002002002",
                    Telefono = "3222222222",
                    Email = "recepcion@mallungo.com",
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Persona
                {
                    Id = 3,
                    NombreCompleto = "Juan Pérez",
                    DocumentoIdentidad = "3003003003",
                    Telefono = "3333333333",
                    Email = "juanperez@gmail.com",
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

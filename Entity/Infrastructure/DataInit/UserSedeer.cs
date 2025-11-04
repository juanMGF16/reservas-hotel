using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class UsuarioSeeder : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new Usuario
                {
                    Id = 1,
                    PersonaId = 1, // Carlos
                    UserName = "admin",
                    Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", // admin123
                    HotelId = 1,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Usuario
                {
                    Id = 2,
                    PersonaId = 2, // Laura
                    UserName = "laura",
                    Password = "5d37ed314cf2b5c8462b52b12cd512e2ac4a180e75598da4f12bfb0dea6d0a67", // recep123
                    HotelId = 1,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Usuario
                {
                    Id = 3,
                    PersonaId = 3, // Juan
                    UserName = "juan",
                    Password = "186474c1f2c2f735a54c2cf82ee8e87f2a5cd30940e280029363fecedfc5328c", // client123
                    HotelId = null,
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

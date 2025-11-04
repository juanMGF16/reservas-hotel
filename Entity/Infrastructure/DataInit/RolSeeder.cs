using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class RolSeeder : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new Rol
                {
                    Id = 1,
                    Name = "Admin",
                    Description = "Administrador del sistema",
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Rol
                {
                    Id = 2,
                    Name = "Cliente",
                    Description = "Usuario cliente/huésped",
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new Rol
                {
                    Id = 3,
                    Name = "Recepcion",
                    Description = "Gestión de reservas y check-in",
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

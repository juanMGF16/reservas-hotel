using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class UsuarioRolSeeder : IEntityTypeConfiguration<UsuarioRol>
    {
        public void Configure(EntityTypeBuilder<UsuarioRol> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new UsuarioRol
                {
                    Id = 1,
                    UsuarioId = 1,  // admin
                    RolId = 1,      // Admin
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new UsuarioRol
                {
                    Id = 2,
                    UsuarioId = 2,  // Laura
                    RolId = 3,      // Recepcion
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                },
                new UsuarioRol
                {
                    Id = 3,
                    UsuarioId = 3, // Juan
                    RolId = 2,     // Cliente
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

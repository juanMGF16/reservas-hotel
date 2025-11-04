using Entity.Domain.Models.Hoteleria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Infrastructure.DataInit
{
    public class EmpleadoSeeder : IEntityTypeConfiguration<Empleado>
    {
        public void Configure(EntityTypeBuilder<Empleado> builder)
        {
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            var date = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new Empleado
                {
                    Id = 1,
                    PersonaId = 2, // Laura Fernández
                    Cargo = "Recepcionista",
                    Active = true,
                    IsDeleted = false,
                    CreatedAt = date
                }
            );
        }
    }
}

using Entity.DTOs.Hoteleria.Default;
using Entity.Validations.Modules.Generic;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Validations.Modules.Hoteleria
{
    public class HabitacionDtoValidator : AbstractValidator<HabitacionDto>
    {
        public HabitacionDtoValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.HotelId).IdRules();

            RuleFor(x => x.Numero)
                .NotEmpty().WithMessage("El número de habitación es obligatorio.")
                .Length(1, 10).WithMessage("El número no debe exceder los 10 caracteres.");

            RuleFor(x => x.PrecioBase)
                .GreaterThan(0).WithMessage("El precio debe ser mayor a 0.");
        }
    }
}

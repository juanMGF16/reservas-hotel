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
    public class ReservaDtoValidator : AbstractValidator<ReservaDto>
    {
        public ReservaDtoValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.ClienteId).IdRules();

            RuleFor(x => x.FechaEntrada)
                .NotEmpty().WithMessage("La fecha de entrada es obligatoria.");

            RuleFor(x => x.FechaSalida)
                .GreaterThan(x => x.FechaEntrada)
                .WithMessage("La fecha de salida debe ser mayor a la de entrada.");

            RuleFor(x => x.Total)
                .GreaterThanOrEqualTo(0).WithMessage("El total no puede ser negativo.");
        }
    }
}

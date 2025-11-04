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
    public class EmpleadoDtoValidator : AbstractValidator<EmpleadoDto>
    {
        public EmpleadoDtoValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.PersonaId).IdRules();

            RuleFor(x => x.Cargo)
                .NotEmpty().WithMessage("El cargo es obligatorio.")
                .Length(3, 80).WithMessage("El cargo debe tener entre 3 y 80 caracteres.");
        }
    }
}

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
    public class UsuarioDtoValidator : AbstractValidator<UsuarioDto>
    {
        public UsuarioDtoValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.PersonaId).IdRules();

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("El usuario es obligatorio.")
                .Length(4, 50).WithMessage("El usuario debe tener entre 4 y 50 caracteres.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                .Length(6, 80).WithMessage("La contraseña debe tener entre 6 y 80 caracteres.");
        }
    }
}

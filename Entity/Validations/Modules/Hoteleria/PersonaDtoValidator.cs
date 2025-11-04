using Entity.DTOs.Hoteleria.Default;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Validations.Modules.Hoteleria
{
    public class PersonaDtoValidator : AbstractValidator<PersonaDto>
    {
        public PersonaDtoValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.NombreCompleto)
                .NotEmpty().WithMessage("El nombre completo es obligatorio.")
                .Length(5, 150).WithMessage("El nombre completo debe tener entre 5 y 150 caracteres.");

            RuleFor(x => x.DocumentoIdentidad)
                .NotEmpty().WithMessage("El documento es obligatorio.")
                .Length(6, 20).WithMessage("El documento debe tener entre 6 y 20 caracteres.");

        }
    }
}

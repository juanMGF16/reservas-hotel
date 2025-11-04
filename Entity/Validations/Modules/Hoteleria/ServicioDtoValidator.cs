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
    public class ServicioDtoValidator : AbstractValidator<ServicioDto>
    {
        public ServicioDtoValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Name).NameRules();
            RuleFor(x => x.Description).DescriptionRules();

            RuleFor(x => x.Precio)
                .GreaterThan(0).WithMessage("El precio debe ser mayor a 0.");
        }
    }
}

using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class ItemClassValidator : AbstractValidator<ItemClassEntity>
    {
        public ItemClassValidator()
        {

            RuleFor(e => e.Description)
            .NotEmpty()
            .NotNull()
            .MinimumLength(2) ;
        }
    }
}

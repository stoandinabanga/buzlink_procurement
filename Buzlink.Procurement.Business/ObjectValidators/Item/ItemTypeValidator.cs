using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class ItemTypeValidator : AbstractValidator<ItemTypeEntity>
    {
        public ItemTypeValidator()
        {
            RuleFor(e => e.Description)
            .NotEmpty()
            .NotNull() ;
        }
    }
}

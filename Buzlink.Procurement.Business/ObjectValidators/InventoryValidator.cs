using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class InventoryValidator : AbstractValidator<InventoryEntity>
    {
        public InventoryValidator()
        {

        RuleFor(e => e.CompanyId)
        .NotEmpty().WithMessage("Invalid Company")
        .NotNull().WithMessage("Invalid Company")
        .MaximumLength(38).WithMessage("Invalid Company Id length");


            RuleFor(e => e.TransDate)
            .NotEmpty()
            .NotNull() ;

            RuleFor(e => e.Reference)
           .NotEmpty()
           .NotNull();

        }
    }
}

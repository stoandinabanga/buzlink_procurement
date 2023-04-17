using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class SupplierValidator : AbstractValidator<SupplierEntity>
    {
        public SupplierValidator()
        {
        RuleFor(e => e.CompanyId)
        .NotEmpty().WithMessage("Invalid Company")
        .NotNull().WithMessage("Invalid Company")
        .MaximumLength(38).WithMessage("Invalid Company Id length");


        RuleFor(e => e.TradeName)
        .NotEmpty()
        .NotNull();
        }
    }
}

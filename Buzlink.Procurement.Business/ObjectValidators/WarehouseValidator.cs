using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class WarehouseValidator : AbstractValidator<BranchEntity>
    {
        public WarehouseValidator()
        {

            RuleFor(e => e.CompanyId)
            .NotEmpty().WithMessage("Select company first")
            .NotNull() .WithMessage("Select company first")
       ;
             
            RuleFor(e => e.Description)
            .NotEmpty()
            .NotNull();

        }
    }
}

using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class StockAdjustmentValidator : AbstractValidator<StockAdjustmentEntity>
    {
        public StockAdjustmentValidator()
        {
            RuleFor(e => e.CompanyId)
    .NotEmpty().WithMessage("Invalid Company")
    .NotNull().WithMessage("Invalid Company")
    .MaximumLength(38).WithMessage("Invalid Company Id length");


            RuleFor(e => e.TransDate)
           .NotEmpty()
           .NotNull();

            RuleFor(e => e.Reference)
           .NotEmpty()
           .NotNull();

            RuleFor(e => e.BranchId)
           .NotEmpty().WithMessage("Branch is required")
           .NotNull().WithMessage("Branch is required");

            RuleFor(e => e.ItemId)
           .NotEmpty().WithMessage("Select Item first.")
           .NotNull().WithMessage("Select Item first.")
           ;

            RuleFor(e => e.Qty)
           .NotEmpty().WithMessage("Invalid Qty")
           .NotNull().WithMessage("Invalid Qty")
           .NotEqual(0).WithMessage("Invalid Qty");

            RuleFor(e => e.UoM)
            .NotEmpty().WithMessage("Select Unit.")
            .NotNull().WithMessage("Select Unit.")
            ;

        }
    }
}

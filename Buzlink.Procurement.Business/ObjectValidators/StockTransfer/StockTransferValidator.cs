using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class StockTransferValidator : AbstractValidator<StockTransferEntity>
    {
        public StockTransferValidator()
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

         RuleFor(e => e.FromBranchId)
        .NotEmpty().WithMessage("Branch is required")
        .NotNull().WithMessage("Branch is required");

            RuleFor(e => e.ToBranchId)
            .NotEmpty().WithMessage("Branch is required")
            .NotNull().WithMessage("Branch is required");


            RuleForEach(model => model.Items).SetValidator(new StockTransferChildValidator());
        }
    }
  
   internal class StockTransferChildValidator : AbstractValidator<StockTransferDetailEntity>
    {
        public StockTransferChildValidator()
        {
           RuleFor(e => e.ItemId)
          .NotEmpty().WithMessage("Enter Item")
          .NotNull().WithMessage("Enter Item")
          ;

          RuleFor(e => e.ItemName)
          .NotEmpty().WithMessage("Enter Item")
          .NotNull().WithMessage("Enter Item");

          RuleFor(e => e.Qty)
          .NotEmpty()
          .NotNull()
          .GreaterThan(0)
          ;

           RuleFor(e => e.UoM)
          .NotEmpty()
          .NotNull()  
          ;

        }
    }
}

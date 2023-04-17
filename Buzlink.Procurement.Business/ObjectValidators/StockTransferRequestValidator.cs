using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class StockTransferRequestValidator : AbstractValidator<StockTransferRequestEntity>
    {
        public StockTransferRequestValidator()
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

            RuleFor(e => e.BranchId)
           .NotEmpty().WithMessage("Select Branch")
           .NotNull().WithMessage("Select Branch")
           ;
            RuleForEach(model => model.Items).SetValidator(new StockRequestChildValidator());
        }
    }
  
   internal class StockRequestChildValidator : AbstractValidator<StockTransferRequestDetailEntity>
    {
        public StockRequestChildValidator()
        {
           RuleFor(e => e.ItemId)
          .NotEmpty().WithMessage("Invalid Item")
          .NotNull().WithMessage("Invalid Item");

          RuleFor(e => e.ItemName)
          .NotEmpty().WithMessage("Invalid Item")
          .NotNull().WithMessage("Invalid Item");

          RuleFor(e => e.Qty)
          .NotEmpty().WithMessage("Invalid Qty")
          .NotNull().WithMessage("Invalid Qty")
          .GreaterThan(0).WithMessage("Invalid Qty")
          ;

         RuleFor(e => e.UoM)
          .NotEmpty().WithMessage("Invalid UoM")
          .NotNull().WithMessage("Invalid UoM")
          ; 
        }
    }
}

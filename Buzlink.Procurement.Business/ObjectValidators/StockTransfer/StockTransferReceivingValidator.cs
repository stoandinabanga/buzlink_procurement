using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class StockTransferReceivingValidator : AbstractValidator<StockTransferReceivingEntity>
    {
        public StockTransferReceivingValidator()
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
            .NotEmpty().WithMessage("Branch is required")
            .NotNull().WithMessage("Branch is required");

            RuleFor(e => e.FromBranchId)
            .NotEmpty().WithMessage("Branch is required")
            .NotNull().WithMessage("Branch is required");


            RuleForEach(model => model.Items).SetValidator(new StockTransferReceivingChildValidator());
        }
    }
  
   internal class StockTransferReceivingChildValidator : AbstractValidator<StockTransferReceivingDetailEntity>
    {
        public StockTransferReceivingChildValidator()
        {
           RuleFor(e => e.ItemId)
          .NotEmpty().WithMessage("Enter Item")
          .NotNull().WithMessage("Enter Item")
          ;

          RuleFor(e => e.ItemName)
          .NotEmpty().WithMessage("Enter Item")
          .NotNull().WithMessage("Enter Item");

          RuleFor(e => e.ReceivedQty)
          .NotEmpty()
          .NotNull()
          .GreaterThan(0)
          ;

           RuleFor(e => e.ReceivedUoM)
          .NotEmpty().WithMessage(x=>"Invalid Unit for " + x.ItemName)
          .NotNull().WithMessage(x=>"Invalid Unit for " + x.ItemName)
          ;

        }
    }
}

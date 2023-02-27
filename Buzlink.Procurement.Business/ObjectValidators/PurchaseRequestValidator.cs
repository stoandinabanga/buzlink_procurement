using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class PurchaseRequestValidator : AbstractValidator<PurchaseRequestEntity>
    {
        public PurchaseRequestValidator()
        { 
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

            RuleForEach(model => model.Items).SetValidator(new PurchaseRequestChildValidator());
        }
    }
  
   internal class PurchaseRequestChildValidator : AbstractValidator<PurchaseRequestDetailEntity>
    {
        public PurchaseRequestChildValidator()
        {
           RuleFor(e => e.ItemId)
          .NotEmpty()
          .NotNull();

          RuleFor(e => e.ItemName)
          .NotEmpty()
          .NotNull();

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

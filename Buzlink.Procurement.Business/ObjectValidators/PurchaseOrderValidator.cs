using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class PurchaseOrderValidator : AbstractValidator<PurchaseOrderEntity>
    {
        public PurchaseOrderValidator()
        { 
            RuleFor(e => e.TransDate)
            .NotEmpty()
            .NotNull() ;

            RuleFor(e => e.Reference)
           .NotEmpty()
           .NotNull();

            RuleFor(e => e.BranchId)
           .NotEmpty()
           .NotNull();

            RuleFor(e => e.SupplierId)
           .NotEmpty()
           .NotNull();

            RuleFor(e => e.TermName)
            .NotEmpty()
            .NotNull();

            RuleFor(e => e.TermDays)
            .NotEmpty()
            .NotNull();

            RuleForEach(model => model.Items).SetValidator(new PurchaseOrderChildValidator());

        }
    }
  
   internal class PurchaseOrderChildValidator : AbstractValidator<PurchaseOrderDetailEntity>
    {
        public PurchaseOrderChildValidator()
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

        RuleFor(e => e.Price)
        .NotEmpty()
        .NotNull()
        .GreaterThanOrEqualTo(0)
        ;


        }
    }
}

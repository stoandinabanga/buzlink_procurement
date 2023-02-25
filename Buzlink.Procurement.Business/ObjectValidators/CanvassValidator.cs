using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class CanvassValidator : AbstractValidator<CanvassEntity>
    {
        public CanvassValidator()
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


            RuleForEach(model => model.Items).SetValidator(new CanvassChildValidator());
        }
    }
  
   internal class CanvassChildValidator : AbstractValidator<CanvassDetailEntity>
    {
        public CanvassChildValidator()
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

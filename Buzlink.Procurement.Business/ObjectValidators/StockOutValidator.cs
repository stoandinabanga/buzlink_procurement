using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class StockOutValidator : AbstractValidator<StockOutEntity>
    {
        public StockOutValidator()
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

            RuleForEach(model => model.Items).SetValidator(new StockOutChildValidator());

        }
    }
  
   internal class StockOutChildValidator : AbstractValidator<StockOutDetailEntity>
    {
        public StockOutChildValidator()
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

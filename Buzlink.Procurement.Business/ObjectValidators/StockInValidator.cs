using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class StockInValidator : AbstractValidator<StockInEntity>
    {
        public StockInValidator()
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

            RuleForEach(model => model.Items).SetValidator(new StockInChildValidator());

        }
    }
  
   internal class StockInChildValidator : AbstractValidator<StockInDetailEntity>
    {
        public StockInChildValidator()
        {
            RuleFor(e => e.ItemId)
            .NotEmpty()
            .NotNull();

            RuleFor(e => e.ItemName)
            .NotEmpty()
            .NotNull();

            RuleFor(e => e.ReceivedQty)
            .NotEmpty()
            .NotNull()
            .GreaterThan(0)
            .LessThanOrEqualTo((e)=> e.BalanceQty) ;

            RuleFor(e => e.ReceivedUoM)
            .NotEmpty()
            .NotNull()  ;

        }
    }
}

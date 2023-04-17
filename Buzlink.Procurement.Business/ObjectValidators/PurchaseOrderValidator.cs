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

            RuleFor(e => e.SupplierId)
            .NotEmpty().WithMessage("Supplier is required")
            .NotNull().WithMessage("Supplier is required");

            RuleFor(e => e.TermName)
            .NotEmpty().WithMessage("Term is required")
            .NotNull().WithMessage("Term is required");

            RuleForEach(model => model.Items).SetValidator(new PurchaseOrderChildValidator());
        }
    }
  
   internal class PurchaseOrderChildValidator : AbstractValidator<PurchaseOrderDetailEntity>
    {
        public PurchaseOrderChildValidator()
        {

           RuleFor(e => e.ItemId)
          .NotEmpty().WithMessage("Item Name must not be empty")
          .NotNull().WithMessage("Item Name must not be empty")
          ;

          RuleFor(e => e.Qty)
                .NotEmpty().WithMessage("Quantiy must not be empty")
                .NotNull().WithMessage("Quantiy must not be empty")
                .GreaterThan(0).WithMessage("Quantiy must be greaterthan 0") 
          ;

            RuleFor(e => e.UoM)
            .NotEmpty().WithMessage("Unit must not be empty")
            .NotNull().WithMessage("Unit must not be empty")
            ;

            RuleFor(e => e.Price)
                .NotEmpty().WithMessage("Price must not be empty")
                .NotNull().WithMessage("Price must not be empty")
                .GreaterThan(0).WithMessage("Price must be greaterthan 0")
          ;

        }
    }
}

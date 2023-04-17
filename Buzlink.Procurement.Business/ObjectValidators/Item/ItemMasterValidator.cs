using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    public class ItemMasterValidator : AbstractValidator<ItemMasterEntity>
    {
        public ItemMasterValidator()
        {
            RuleFor(e => e.CompanyId)
            .NotEmpty().WithMessage("Invalid Company")
            .NotNull().WithMessage("Invalid Company")
            .MaximumLength(38).WithMessage("Invalid Company Id length");

            RuleFor(e => e.Code)
            .NotEmpty()
            .NotNull()
            .MinimumLength(2) ;

            RuleFor(e => e.Description)
            .NotEmpty()
            .NotNull()
            .MinimumLength(2) ;

            RuleFor(e => e.UoM)
            .NotEmpty().WithMessage("Unit must not be empty") 
            .NotNull()   .WithMessage("Unit must not be empty");

            RuleFor(e => e.ClassId)
           .NotEmpty().WithMessage("Invalid Class")
           .NotNull().WithMessage("Invalid Class") 
           ;

            RuleFor(e => e.Type)
           .NotEmpty().WithMessage("Invalid Type")
           .NotNull().NotNull().WithMessage("Invalid Type")
           ;

            //When(e => e.MonitorROP, () =>
            //{
            //    RuleFor(e => e.ReorderPoint)
            //    .NotEmpty().WithMessage("Enter Reorder Point value")
            //    .NotNull().WithMessage("Enter Reorder Point value")
            //    .GreaterThan(0).WithMessage("Enter Reorder Point value")
            //    ;
            //});

            //RuleForEach(e => e.Packings)
            // .SetValidator(new PackingValidator());

        }
    }

    public class PackingValidator : AbstractValidator<PackingEntity>
    {
        public PackingValidator()
        {

            RuleFor(e => e.UnitCode)
           .NotEmpty().WithMessage("Unit Code is required")
           .NotNull().WithMessage("Unit Code is required")
           ;

            RuleFor(e => e.UnitDescription)
         .NotEmpty().WithMessage("Unit Description is required")
         .NotNull().WithMessage("Unit Description is required")
         ;

            RuleFor(e => e.ItemId)
        .NotEmpty().WithMessage("Item not set for qty of packing")
        .NotNull().WithMessage("Item not set for qty of packing")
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

        }
    }
}

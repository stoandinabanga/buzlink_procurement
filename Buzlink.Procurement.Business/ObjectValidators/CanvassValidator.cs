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

          RuleFor(e => e.UoM)
          .NotEmpty()
          .NotNull()  
          ;

        When(e => !string.IsNullOrEmpty(e.Supplier1Id), () => {
            RuleFor(e => e.PPU1).NotNull().WithMessage(e => $"Invalid {e.Supplier1Name} price");
            RuleFor(e => e.PPU1).NotEmpty().WithMessage(e => $"Invalid {e.Supplier1Name} price");
            RuleFor(e => e.PPU1).GreaterThan(0).WithMessage(e => $"Invalid {e.Supplier1Name} price");
        });

        When(e => !string.IsNullOrEmpty(e.Supplier2Id), () => {
            RuleFor(e => e.PPU2).NotNull().WithMessage(e => $"Invalid {e.Supplier2Name} price");
            RuleFor(e => e.PPU2).NotEmpty().WithMessage(e => $"Invalid {e.Supplier2Name} price");
            RuleFor(e => e.PPU2).GreaterThan(0).WithMessage(e => $"Invalid {e.Supplier2Name} price");
        });

        When(e => !string.IsNullOrEmpty(e.Supplier3Id), () => {
            RuleFor(e => e.PPU3).NotNull().WithMessage(e => $"Invalid {e.Supplier3Name} price");
            RuleFor(e => e.PPU3).NotEmpty().WithMessage(e => $"Invalid {e.Supplier3Name} price");
            RuleFor(e => e.PPU3).GreaterThan(0).WithMessage(e => $"Invalid {e.Supplier3Name} price");
        });
        }
    }
}

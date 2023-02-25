using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class ItemMasterValidator : AbstractValidator<ItemMasterEntity>
    {
        public ItemMasterValidator()
        {
            RuleFor(e => e.Code)
            .NotEmpty()
            .NotNull()
            .MinimumLength(2) ;

            RuleFor(e => e.Description)
            .NotEmpty()
            .NotNull()
            .MinimumLength(2) ;

            RuleFor(e => e.UoM)
            .NotEmpty()
            .NotNull() 
            .WithMessage("UoM must not be empty");

            RuleFor(e => e.ClassId)
           .NotEmpty()
           .NotNull() ;

            RuleFor(e => e.Type)
           .NotEmpty()
           .NotNull() ;
        }
    }
}

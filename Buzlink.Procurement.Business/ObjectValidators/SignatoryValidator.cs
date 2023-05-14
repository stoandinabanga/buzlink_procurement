using Buzlink.Procurement.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    internal class SignatoryValidator : AbstractValidator<SignatoryEntity>
    {
        public SignatoryValidator()
        {
        RuleFor(e => e.CompanyId)
        .NotEmpty().WithMessage("Invalid Company")
        .NotNull().WithMessage("Invalid Company")
        .MaximumLength(38).WithMessage("Invalid Company Id length");


        RuleFor(e => e.FullName)
        .NotEmpty().WithMessage("Invalid Name")
        .NotNull().WithMessage("Invalid Name");

      RuleFor(e => e.Position)
        .NotEmpty().WithMessage("Invalid Position")
        .NotNull().WithMessage("Invalid Position");


        }



    }
}

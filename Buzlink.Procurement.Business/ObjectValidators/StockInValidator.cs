using Buzlink.Common.Domain;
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
            RuleFor(e => e.CompanyId)
    .NotEmpty().WithMessage("Invalid Company")
    .NotNull().WithMessage("Invalid Company")
    .MaximumLength(38).WithMessage("Invalid Company Id length");


            RuleFor(e => e.TransDate)
           .NotEmpty()
           .NotNull();

            RuleFor(e => e.Reference)
           .NotEmpty()
           .NotNull();

            RuleFor(e => e.BranchId)
            .NotEmpty().WithMessage("Branch is required")
            .NotNull().WithMessage("Branch is required");

            //PO
            When(e => e.type == 1, () => {
                RuleFor(e => e.SupplierId)
                .NotEmpty().WithMessage("Supplier is required")
                .NotNull().WithMessage("Supplier is required");
            });

            //Direct
            When(e => e.type == 0 && DataManager.AppSettingsManager.GetAppSettingsValue(AppSettingRole.OTHER_STOCKIN_SUPPLIER.GROUP ,AppSettingRole.OTHER_STOCKIN_SUPPLIER.DESCRIPTION), () => {
                 RuleFor(e => e.SupplierId)
                .NotEmpty().WithMessage("Supplier is required")
                .NotNull().WithMessage("Supplier is required");
            });
            RuleForEach(model => model.Items).SetValidator(new StockInChildValidator());
        }
    }
  
   internal class StockInChildValidator : AbstractValidator<StockInDetailEntity>
    {
        public StockInChildValidator()
        {
            RuleFor(e => e.ItemId)
            .NotEmpty().WithMessage("Select Item first.")
            .NotNull().WithMessage("Select Item first.")
            ;

            RuleFor(e => e.ItemName)
           .NotEmpty().WithMessage("Select Item first.")
           .NotNull().WithMessage("Select Item first.")
           ;

            RuleFor(e => e.ReceivedQty)
           .NotEmpty()
           .NotNull()
           .GreaterThan(0);

            RuleFor(e => e.ReceivedUoM)
            .NotEmpty().WithMessage("Select Unit of receive quantity.")
            .NotNull().WithMessage("Select Unit of receive quantity.")
            ;

        }
    }
}

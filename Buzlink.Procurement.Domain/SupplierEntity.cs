using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{

    [Table("supplier", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public  class SupplierEntity: BaseEntity
    {
        [MaxLength(100)]
        public string Code { get; set; }
        [MaxLength(100)]
        public string TradeName { get; set; }
        [MaxLength(100)]
        public string BusinessName  { get; set; }
        public string ContactName { get; set; }
        [MaxLength(50)]
        public string ContactNo { get; set; }
        public string Address  { get; set; }
        [MaxLength(50)]
        public string Email { get; set; }
        [MaxLength(20)]
        public string TermType { get; set; }
        public int TermDays { get; set; }
        public double CreditLimit  { get; set; }
        public  bool Accredited  { get; set; }
        [MaxLength(20)]
        public  string VatName    { get; set; }
        public double VatPercent   { get; set; } 
        [MaxLength(20)]
        public string TIN { get; set; }
        [MaxLength(20)]
        public string SEC { get; set; }
        [MaxLength(20)]
        public string Reg2303 { get; set; }

        public string UserId { get; set; }
        public string User { get; set; }

        public SupplierEntity()
        {
            Status = "Active";
        }

    }
}

using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
 public  class SupplierEntity: BaseEntity
    {
        public string Code { get; set; }
        public string TradeName { get; set; }
        public string BusinessName  { get; set; }
        public string ContactName { get; set; }
        public string ContactNo { get; set; }
        public string Address  { get; set; }

        public string Email { get; set; }
        public string TermType { get; set; }
        public string TermDays { get; set; }
        public double CreditLimit  { get; set; }
        public  bool Accredited  { get; set; } 
        public  string VatName    { get; set; }
        public double VatPercent   { get; set; }

        public string TIN { get; set; }
        public string SEC { get; set; }
        public string Reg2303 { get; set; }
    }
}

using Buzlink.Common.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
    [Table("warehouse", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class WarehouseEntity  : BaseEntity
    {
        public string CompanyId { get; set; }
        public string ParentId { get; set; }
        public string Code { get; set; }
        public string Contact  { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
    }
}

using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain.Entities
{
    public class PurchaseRequestEntity:BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public int ProjectId { get; set; }
        public int DepartmentId { get; set; }

    }
}

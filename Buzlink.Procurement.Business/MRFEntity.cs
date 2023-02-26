using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
   public class MRFEntity:BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string BranchId { get; set; }

    }
}

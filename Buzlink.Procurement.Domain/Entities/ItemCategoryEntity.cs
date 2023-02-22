using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain.Entities
{
  public  class  ItemClassEntity:BaseEntity
    {
        public string ParentId  { get; set; }
        public string code  { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }  

    }
}

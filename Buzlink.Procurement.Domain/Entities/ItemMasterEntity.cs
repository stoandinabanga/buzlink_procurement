using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain.Entities
{
  public  class ItemMasterEntity:BaseEntity
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string Uom { get; set; }
        public string ImageUrl { get; set; }
        public string Category { get; set; }
        public string Type { get; set; } //Invetory|Comumable|Assembly
        public bool Active { get; set; }
    }
}

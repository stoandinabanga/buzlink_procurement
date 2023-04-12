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
    [Table("item_class", Schema =  SCHEMA.PROCUREMENT_SCHEMA)]
    public  class  ItemClassEntity:BaseEntity
    {
        public string ParentId  { get; set; }
        public string Description { get; set; } 
        public int ordering  { get; set; }
    }
}

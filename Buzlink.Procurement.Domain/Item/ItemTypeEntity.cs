using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
    [Table("item_type", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public  class  ItemTypeEntity:BaseEntity
    {
        public string Description { get; set; }

    }
}

using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
    [Table("printable_approver", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class PrintableNameEntity:BaseEntity 
    {
        public string Type { get; set; }
        public string FullName { get; set; }
        public string Position  { get; set; }
        public PrintableNameEntity()
        {
            Status = "Active";
        }
    } 

}
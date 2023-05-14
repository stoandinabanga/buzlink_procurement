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

    [Table("signatory", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public  class SignatoryEntity: BaseEntity
    {
        [MaxLength(100)]
        public string TransType { get; set; }
        [MaxLength(100)]
        public string FullName  { get; set; }
        public string Position  { get; set; } 
        public string SignatoryUserId  { get; set; }
        //creator
        public string UserId { get; set; }
        public string User { get; set; }

        public SignatoryEntity()
        {
            Status = "Active";
        }  
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI 
{
    public enum MRFSTATUS 
    {
        For_Approval,
        Approved,
        Declined,
        Cancelled
    }

    public enum STOCKINSTATUS 
    {
        For_Approval ,
        Approved,
        Declined,
        Cancelled
    }

    public enum STOCKOUTSTATUS 
    {
        For_Approval,
        Approved,
        Declined,
        Cancelled 
    }

    public enum STOCKINTYPE
    {
        PO,
        TRANSFER,
        DIRECT,
    }
    public enum STOCKOUTTYPE
    {
        TRANSFER,
        CONSUMPTION,
        WASTAGE,
        EXPIRED,
    }

    public enum ENTRY_TYPE
    {
        CREATE,
        EDIT,
        APPROVAL 
    }

}

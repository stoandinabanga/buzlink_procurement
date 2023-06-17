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
        DIRECT,
        CUSTOMER_RETURN
    }


    public enum STOCKOUTTYPE
    {
        CONSUMPTION,
        WASTAGE,
        EXPIRED,
        RETURNTOSUPPLIER,
    }


    public enum ENTRY_TYPE
    {
        CREATE,
        EDIT,
        VIEW, 
        APPROVAL 
    }

}

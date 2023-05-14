using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI
{
    
   public class SignatoryTypes
    {
            private SignatoryTypes(string value) { Value = value; }
            public string Value { get; private set; }
            public static SignatoryTypes MRF { get { return new SignatoryTypes("Material Request Form"); } }
            public static SignatoryTypes PR  { get { return new SignatoryTypes("Purchase Request"); } }
            public static SignatoryTypes Canvass { get { return new SignatoryTypes("Canvass"); } }
            public static SignatoryTypes PO  { get { return new SignatoryTypes("Purchase Order"); } }
            public static SignatoryTypes StockTransfer { get { return new SignatoryTypes("Stock Transfer"); } }
            public static SignatoryTypes StockTransferReceiving { get { return new SignatoryTypes("Stock Transfer Receiving"); } }
            public static SignatoryTypes StockOut { get { return new SignatoryTypes("Stock Out"); } }
            public override string ToString()
            {
                return Value;
            }
        }
    }

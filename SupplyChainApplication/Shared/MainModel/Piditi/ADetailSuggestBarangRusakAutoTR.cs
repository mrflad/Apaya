using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class ADetailSuggestBarangRusakAutoTR
    {

        public int IdHeaderSuggestBarangRusak { get; set; }
        public string ItemNo { get; set; }
        public Int32 Quantity { get; set; } = 0;
        public string LotNo { get; set; }
        public string sourceofSupplied { get; set; }
        public string HeaderStore { get; set; }
        public string DetailStore { get; set; }
        public string externalDocumentNo { get; set; } 
        public string Uom { get; set; }
        public string NoBA { get; set; }
        public string StatusSend { get; set; }


        public string AuditUsername { get; set; }
        public string AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
        public string NoBAAutoTR { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class ADetailItemAutoTR
    {

        public int IdDetailSelisihReceiving { get; set; }
        public int IdHeaderSelisihReceiving { get; set; }
        public string ItemNo { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string NoBA { get; set; } = string.Empty;
        public string ShipmentId { get; set; } = string.Empty;
        public string Lottable { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;

        public string OriginalTRNo { get; set; } = string.Empty;
        public string NoBASistem { get; set; } = string.Empty;
        public string IdStatus { get; set; } = string.Empty;
        public string TotalQty { get; set; }
        public string FromSite { get; set; }
        public string NoLM { get; set; } = string.Empty;
        public string Initial { get; set; } = string.Empty;

        public string StatusName { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;

        public string AuditDateTime { get; set; } = string.Empty;
        public string AuditActivity { get; set; } = string.Empty;


    }
}

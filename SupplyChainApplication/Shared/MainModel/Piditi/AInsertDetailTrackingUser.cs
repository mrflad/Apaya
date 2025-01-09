using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class AInsertDetailTrackingUser
    {
        public string ItemNo { get; set; } = string.Empty;
        public decimal TotalQty { get; set; }
        public string Lottable2 { get; set; } = string.Empty;
        public string sourceofSupplied { get; set; } = string.Empty;
        public string store { get; set; } = string.Empty;
        public string uom {  get; set; } = string.Empty;
        public string NoBA { get; set; } = string.Empty;
        public string StatusSend { get; set; } = string.Empty;
        public string ShipmentId { get; set; } = string.Empty;
    }
}

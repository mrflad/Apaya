using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class AInsertDetailTrackingUser
    {
        public string ItemNo { get; set; }
        public decimal TotalQty { get; set; }
        public string Lottable2 { get; set; }
        public string sourceofSupplied { get; set; }
        public string store { get; set; }
        public string uom {  get; set; }
        public string NoBA { get; set; }
        public string StatusSend { get; set; }
    }
}

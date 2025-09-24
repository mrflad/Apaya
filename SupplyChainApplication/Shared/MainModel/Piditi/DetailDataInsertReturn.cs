using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class DetailDataInsertReturn
    {
        public string MESSAGE { get; set; }
        public string ItemNo { get; set; }
        public string Lottable { get; set; }
        public string ShipmentId { get; set; }
        public string BANew { get; set; }
        public string SentStatus { get; set; }
        public string AutoTRBARunningNumber { get; set; }
    }
}

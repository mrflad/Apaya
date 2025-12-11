using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class SentOutstandingV2
    {

        public string ItemNo { get; set; }
        public string ShipmentID { get; set; }
        public string Qty { get; set; }
        public string NoKoli { get; set; }

        public string Initial { get; set; }

    }
}

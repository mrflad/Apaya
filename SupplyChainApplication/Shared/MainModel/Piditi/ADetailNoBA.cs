using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class ADetailNoBA
    {
        public string ShipmentId { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }

        public string TotalQty { get; set; }
        public string UOM { get; set; }
        public string ToSiteId { get; set; }
        public string DepartureSite { get; set; }
        public string NomorBA { get; set; }

        public string BANew { get; set; }
        public string SISA_QTY { get; set; }
        public string Initial { get; set; }
        public string NoLM { get; set; }

        public string KeteranganBarang { get; set; }

        public string StatusBarang { get; set; }
    }
}

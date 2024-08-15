using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class SuggestResult
    {
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string ShipmentId { get; set; }
        public int TotalQty { get; set; }
        public int WaveNumber { get; set; }
    }
}

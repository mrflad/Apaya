using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class ADetailTrBalik
    {

        public int IdHeaderBarangRusak { get; set; }
        public int IdDetailBarangRusak { get; set; }
        public string Initial { get; set; }
        public Int32 WaveNumber { get; set; }
        public string ShipmentId { get; set; }
        public Int32 IdStatus { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public int TotalQty { get; set; }
    }
}

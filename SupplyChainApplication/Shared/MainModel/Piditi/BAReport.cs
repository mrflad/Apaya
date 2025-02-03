using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class BAReport
    {
        public string Initial { get; set; }
        public string WaveNumber { get; set; }
        public string NomorBA { get; set; }
        public string NomorBASystem { get; set; }
        public string ShipmentId { get; set; }
        public string StatusName { get; set; }
        public string OriginalTRNo { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public int TotalQty { get; set; }
        public string UOM { get; set; }
        public string KeteranganBarang { get; set; }
        public string StatusBarang { get; set; }
        public string AuditDateTime { get; set; }
        public string ToSideID { get; set; }

        public string Keterangan_Comment { get; set; }
    }
}

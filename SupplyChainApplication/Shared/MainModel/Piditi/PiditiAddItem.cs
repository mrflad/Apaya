using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class PiditiAddItem
    {
        public string IdHeaderPicklist { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;

        public string Lottable { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public string WaveNumber { get; set; } = string.Empty;
        public string IdHeaderSuggestBarangRusak { get; set; } = string.Empty;
        public string ShipmentID { get; set; } = string.Empty;
        public string Keterangan { get; set; } = string.Empty;

        public string Decition { get; set; } = string.Empty;
        public string QTY { get; set; } = string.Empty;



    }
}

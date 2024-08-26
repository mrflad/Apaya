using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class AddOn
    {
        public string ItemNo { get; set; }
        public string NoKoli { get; set; }
        public string Description { get; set; }
        public string Initial { get; set; }

        public string UOM { get; set; }

        public string Qty { get; set; }
        public string Lottable2 { get; set; }
        public DateTime? TanggalKadaluarsa { get; set; }
        public string Keterangan { get; set; }
        public bool ShowInput { get; set; } = false;
        public string Remark { get; set; }
        public string Comment { get; set; }

    }
}

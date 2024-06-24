using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class AddOn
    {
        public int Qty { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public string Keterangan { get; set; }
        public DateTime? TanggalKadaluarsa { get; set; }
        public bool ShowInput { get; set; } = false;
        public string Remark { get; set; }

    }
}

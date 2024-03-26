using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class InsertDetailDataTokoItem
    {
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public decimal TotalQty { get; set; }
        public DateTime? TanggalKadaluarsa { get; set; }

    }
}

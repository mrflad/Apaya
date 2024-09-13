using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class AInsertDetailEditBarangRusakModel
    {
        public string itemNo { get; set; } = string.Empty;
        public int Quantity { get; set; } = 0;
        public string lottable { get; set; } = string.Empty;
        public string reason { get; set; } = string.Empty;
        public string desicion { get; set; } = string.Empty;

    }
}

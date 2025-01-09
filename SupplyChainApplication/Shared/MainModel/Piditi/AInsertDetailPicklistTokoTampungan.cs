using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class AInsertDetailPicklistTokoTampungan
    {
        public string ItemNo { get; set; }= string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Lottable2 { get; set; } = string.Empty;
        public decimal TotalQty { get; set; } 

        public string UOM { get; set; } = string.Empty;

    }
}

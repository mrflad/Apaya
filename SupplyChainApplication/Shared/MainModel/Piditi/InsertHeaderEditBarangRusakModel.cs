using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class InsertHeaderEditBarangRusakModel
    {
        public Int32 ToSiteId { get; set; }
        public string DepartureSite { get; set; }
        public string Initial { get; set; }
        public string externalDocumentNo { get; set; }
        public string IdDetailSuggestBarangRusak { get; set; }

        public string itemNo { get; set; } = string.Empty;
        public int Quantity { get; set; } = 0;
        public int QuantityLama { get; set; } = 0;
        public string lottable { get; set; } = string.Empty;
        public string reason { get; set; } = string.Empty;
        public string desicion { get; set; } = string.Empty;
        public string desicionlama { get; set; } = string.Empty;


    }
}

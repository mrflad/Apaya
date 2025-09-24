using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class ADetailSuggestBarangRusak
    {

        public int IdHeaderSuggestBarangRusak { get; set; }
        public string IdDetailSuggestBarangRusak { get; set; }
        public string Initial { get; set; }
        public string NomorBA { get; set; }
        public string NoBAAutoTR { get; set; }
        public Int32 WaveNumber { get; set; }
        public string ShipmentId { get; set; }
        public Int32 IdStatus { get; set; } = 0;
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public Int32 TotalQty { get; set; }
        public string UOM { get; set; }
        public string store { get; set; }

        public string KeteranganBarang { get; set; }
        public string Decision { get; set; } = string.Empty;

        public string Decisionbaru { get; set; } = string.Empty;
        public string StatusName { get; set; }

        public string BaSistem { get; set; }
        public string StatusSend { get; set; }
        public string AuditDateTime { get; set; }


        public string EditDecision { get; set; } = string.Empty;
        public Int32 TotalQtySetelahEdit { get; set; }
        public bool IsEditing { get; set; }

        public string DepartureSite { get; set; }
        public string NoBAKirimBelakang { get; set; }
        public string from { get; set; }
    }
}

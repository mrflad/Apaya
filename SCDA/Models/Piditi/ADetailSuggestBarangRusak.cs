namespace SCDA.Models.Piditi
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
        public string Decision { get; set; }
        public string StatusName { get; set; }

        public string BaSistem { get; set; }

        public string StatusSend { get; set; }

        public string AuditDateTime { get; set; }

        public string from { get; set; }

        public string DepartureSite { get; set; }
        public string NoBAKirimBelakang { get; set; }


    }
}

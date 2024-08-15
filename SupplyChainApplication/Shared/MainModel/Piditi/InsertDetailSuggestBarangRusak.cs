namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class InsertDetailSuggestBarangRusak
    {
        public Int32 WaveNumber { get; set; }
        public string ShipmentId { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public decimal TotalQty { get; set; }

        public string UOM { get; set; }
        public string KeteranganBarang { get; set; }
        public string Decision { get; set; }
    }
}

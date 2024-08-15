namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class SugestBarangRusakToko
    {
        public string Initial { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string ShipmentId { get; set; }
        public string WaveNumber { get; set; }
        public string Lottable2 { get; set; }
        public int Status { get; set; }
        public int PicklistTotalQty { get; set; }
        public string KeteranganBarang { get; set; }
        public string Remark { get; set; }

        public int BARANGBERMASALAH { get; set; }

        public string UOM { get; set; }
        public string Decision { get; set; }
        public bool ShouldDisplay { get; set; } = true;


    }
}

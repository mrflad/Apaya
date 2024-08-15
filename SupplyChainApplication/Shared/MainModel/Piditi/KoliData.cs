namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class KoliData
    {
        public string NoKoli { get; set; }
        public string ToSiteName { get; set; }
        public string Initial { get; set; }
        public string WaveNumber { get; set; }
        public decimal TotalQty { get; set; } = 0;
        public decimal TotalTR { get; set; } = 0;
    }

}

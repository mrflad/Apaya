namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class DetailPicklist
    {


        public int? InternalShipmentLineNumber { get; set; }
        public int? InternalShipmentNumber { get; set; }
        public string? ShipmentId { get; set; }
        public string? TypeTr { get; set; }
        public string? ItemNo { get; set; }
        public int? WaveNumber { get; set; }
      
        public string ToSiteName { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public decimal? TotalQty { get; set; }
        public string UOM { get; set; }
        public decimal Weight { get; set; }
        public string Comment { get; set; }
        public Int64? LineNumber { get; set; }

    }

}

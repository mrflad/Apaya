namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class DataScale
    {
        public int IdHeaderPiclist { get; set; } = 0;
        public int IdDetailPicklist { get; set; } = 0;
        public string Initial { get; set; } = string.Empty;
        public int WaveNumber { get; set; } = 0;
        public int DepartureSite { get; set; } = 0;
        public int LineNumber { get; set; } = 0;
        public string ToSiteName { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public int InternalShipmentLineNumber { get; set; } = 0;
        public int InternalShipmentNumber { get; set; } = 0;
        public string ShipmentId { get; set; } = string.Empty;
        public string NoKoli { get; set; } = string.Empty;
        public int OriginalTotalQtyPicklist { get; set; } = 0;
        public int AdjustedQtyPicklist { get; set; } = 0;
        public int Diferent { get; set; } = 0;
        public string Lottable2 { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
    }
}

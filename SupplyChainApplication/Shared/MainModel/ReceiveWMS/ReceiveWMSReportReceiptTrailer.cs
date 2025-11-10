namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSReportReceiptTrailer
    {
        public string Warehouse { get; set; } = string.Empty;
        public string ReceiptId { get; set; } = string.Empty;
        public string ReceiptType { get; set; } = string.Empty;
        public int ErpOrderLineNum { get; set; } = 0;
        public string Item { get; set; } = string.Empty;
        public string ItemDesc { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public decimal OriginalTotalQuantityPO { get; set; } = 0;
        public decimal TotalQty { get; set; } = 0;
        public decimal OpenQty { get; set; } = 0;
        public decimal ReceivedQty { get; set; } = 0;
        public string UOM { get; set; } = string.Empty;
        public string PurchaseOrderId { get; set; } = string.Empty;
        public int InternalOrderLineNumber { get; set; } = 0;
        public int PurchaseOrderLineNumber { get; set; } = 0;
        public int InternalReceiptNum { get; set; } = 0;
        public int InternalReceiptLineNum { get; set; } = 0;
        public string TrailerId { get; set; } = string.Empty;
        public string TrailingStatus { get; set; } = string.Empty;
        public string LeadingStatus { get; set; } = string.Empty;
        public string SourceId { get; set; } = string.Empty;
        public string SourceName { get; set; } = string.Empty;
        public string LotControlled { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        public string UserDef1 { get; set; } = string.Empty;
        public decimal Length { get; set; } = 0;
        public decimal Width { get; set; } = 0;
        public decimal Height { get; set; } = 0;
        public string DimensionUm { get; set; } = string.Empty;
        public decimal Volume { get; set; } = 0;
        public decimal TotalVolume { get; set; } = 0;
        public decimal Weight { get; set; } = 0;
        public string WeightUm { get; set; } = string.Empty;
        public decimal TotalWeight { get; set; } = 0;
        public string ItemCategory1 { get; set; } = string.Empty;
        public string ItemCategory2 { get; set; } = string.Empty;
        public string ItemCategory3 { get; set; } = string.Empty;
        public string ItemCategory4 { get; set; } = string.Empty;
        public string ItemCategory5 { get; set; } = string.Empty;
        public string ItemCategory6 { get; set; } = string.Empty;
        public string NoSuratJalan { get; set; } = string.Empty;
    }
}

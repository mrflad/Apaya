namespace SCDA.Models.ReceiveWMS
{
    public class ReceiveWMSDetailDownload
    {
        public string TrailerId { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public string SourceName { get; set; } = string.Empty;
        public int StatusHeader { get; set; } = 0;

        public string ReceiptId { get; set; } = string.Empty;
        public string ReceiptType { get; set; } = string.Empty;
        public string PurchaseOrderId { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public decimal OriginalTotalQuantity { get; set; } = 0;
        public decimal OpenQty { get; set; } = 0;
        public string UOM { get; set; } = string.Empty;
        public bool LotControlled { get; set; } = false;
        public string Notes { get; set; } = string.Empty;
        public int StatusDetail { get; set; } = 0;
        public string Remarks { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.MinValue;
        public string AuditUsername { get; set; } = string.Empty;
        public string NoSuratJalan { get; set; } = string.Empty;

        public DateTime DateFrom { get; set; } = DateTime.MinValue;
        public DateTime DateTo { get; set; } = DateTime.MinValue;
    }
}

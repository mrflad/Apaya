namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSCheckerDownload
    {
        public string TrailerId { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public string SourceName { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public decimal Qty { get; set; } = 0;
        public string UOM { get; set; } = string.Empty;
        public decimal ConvertedLocQty { get; set; } = 0;
        public string ConvertedLocUm { get; set; } = string.Empty;
        public string Lottable { get; set; } = string.Empty;
        public string LotExpiration { get; set; } = string.Empty;
        public string LicencePlate { get; set; } = string.Empty;
        public int Status { get; set; } = 0;
        public string DispositionCode { get; set; } = string.Empty;
        public string DispositionCodeName { get; set; } = string.Empty;
        public string AuditUserName { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.MinValue;

        public DateTime DateFrom { get; set; } = DateTime.MinValue;
        public DateTime DateTo { get; set; } = DateTime.MinValue;

    }
}

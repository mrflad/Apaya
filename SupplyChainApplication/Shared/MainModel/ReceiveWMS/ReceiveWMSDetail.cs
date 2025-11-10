namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSDetail
    {
        public string ReceiveDetailId { get; set; } = string.Empty;
        public string ReceiveHeaderId { get; set; } = string.Empty;
        public string ReceiptId { get; set; } = string.Empty;
        public string ReceiptType { get; set; } = string.Empty;
        public string PurchaseOrderId { get; set; } = string.Empty;
        public int PurchaseOrderLineNumber { get; set; } = 0;
        public int InternalOrderLineNumber { get; set; } = 0;
        public int InternalReceiptNumber { get; set; } = 0;
        public int InternalReceiptLineNumber { get; set; } = 0;
        public string ERPOrderLineNum { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public decimal OriginalTotalQuantity { get; set; } = 0;
        public decimal TotalQty { get; set; } = 0;
        public decimal OpenQty { get; set; } = 0;
        public decimal ReceivedQty { get; set; } = 0;
        public decimal AllocatedQty { get; set; } = 0;
        public decimal DifferentQty => AllocatedQty - OpenQty;
        public string UOM { get; set; } = string.Empty;
        public bool LotControlled { get; set; } = false;
        public string Notes { get; set; } = string.Empty;
        public int Status { get; set; } = 0;
        public string Remarks { get; set; } = string.Empty;
        public string AuditUserName { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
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

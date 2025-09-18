namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSScaleData
    {
        public string ReceiveScaleId { get; set; } = string.Empty;
        public string ReceiveHeaderId { get; set; } = string.Empty;
        public int InternalReceiptNumber { get; set; } = 0;
        public int InternalReceiptLineNumber { get; set; } = 0;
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
        public string Remark { get; set; } = string.Empty;
        public string ReceivingPreferences { get; set; } = string.Empty;
        public int InternalRecContainerNumbers { get; set; } = 0;
        public string DispositionCode { get; set; } = string.Empty;
        public string DispositionCodeName { get; set; } = string.Empty;
        public string AuditUserName { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
    }
}

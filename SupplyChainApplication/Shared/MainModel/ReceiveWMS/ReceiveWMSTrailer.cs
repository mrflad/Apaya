namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSTrailer
    {
        public string ReceiveTrailerId { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string TONo { get; set; } = string.Empty;
        public string LMNo { get; set; } = string.Empty;
        public string TRNo { get; set; } = string.Empty;
        public string GINo { get; set; } = string.Empty;
        public int InternalReceiptNo { get; set; } = 0;
        public string TrailerId { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
        public int Status { get; set; } = 0;
        public string AuditUserName { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;

    }
}

namespace SupplyChainApplication.Shared.MainModel.AutoWave
{
    public class AutoWaveDetail
    {
        public string AutoWaveDetailId { get; set; } = string.Empty;

        public string AutoWaveHeaderId { get; set; } = string.Empty;

        public string FromSiteId { get; set; } = string.Empty;

        public string FromSiteName { get; set; } = string.Empty;

        public string ToSiteId { get; set; } = string.Empty;

        public string ToSiteName { get; set; } = string.Empty;

        public string TransferRequestNo { get; set; } = string.Empty;

        public string InternalShipNum { get; set; } = string.Empty;

        public string InternalShipmentLineNumber { get; set; } = string.Empty;
        public string TypeTR { get; set; } = string.Empty;

        public string ItemNo { get; set; } = string.Empty;

        public string ItemName { get; set; } = string.Empty;

        public decimal QtyBase { get; set; } = 0;
        public bool Active { get; set; } = false;

        public string AuditUserName { get; set; } = string.Empty;

        public DateTime AuditDateTime { get; set; } = DateTime.Now;

        public string AuditActivity { get; set; } = "I";
    }

}

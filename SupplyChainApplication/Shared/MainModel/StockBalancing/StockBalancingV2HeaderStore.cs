namespace SupplyChainApplication.Shared.MainModel.StockBalancing
{
    public class StockBalancingV2HeaderStore
    {
        public int HeaderStoreId { get; set; } = 0;
        public int StockBalancingHeaderId { get; set; } = 0;
        public string ExternalDocumentNo { get; set; } = string.Empty;
        public string FromSiteId { get; set; } = string.Empty;
        public string FromSiteName { get; set; } = string.Empty;
        public string ToSiteId { get; set; } = string.Empty;
        public string ToSiteName { get; set; } = string.Empty;
        public string TRNo { get; set; } = string.Empty;
        public int Status { get; set; } = 0;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDatetime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
    }
}

namespace SupplyChainApplication.Shared.MainModel.StockBalancing
{
    public class StockBalancingHeader
    {
        public int StockBalancingHeaderId { get; set; } = 0;

        public string DocumentNo { get; set; } = string.Empty;

        public DateTime RepsysDate { get; set; } = DateTime.MinValue;

        public string FromSiteId { get; set; } = string.Empty;

        public string? FromSiteName { get; set; } = string.Empty;

        public string ToSiteId { get; set; } = string.Empty;

        public string ToSiteName { get; set; } = string.Empty;

        public string CategoryCode { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string TRNo { get; set; } = string.Empty;

        public int Status { get; set; } = 0;

        public string AuditUsername { get; set; } = string.Empty;

        public DateTime AuditDatetime { get; set; } = DateTime.MinValue;

        public string AuditActivity { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }

}

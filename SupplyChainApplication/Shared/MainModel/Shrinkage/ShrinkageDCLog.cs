namespace SupplyChainApplication.Shared.MainModel.Shrinkage
{
    public class ShrinkageDCLog
    {
        public string DCLogName { get; set; } = string.Empty;
        public string DCCode { get; set; } = string.Empty;
        public string DCName { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string SiteCode { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public int Month { get; set; } = 0;
        public int Year { get; set; } = 0;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDatetime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }

}

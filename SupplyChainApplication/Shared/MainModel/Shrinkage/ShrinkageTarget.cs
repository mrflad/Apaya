namespace SupplyChainApplication.Shared.MainModel.Shrinkage
{
    public class ShrinkageTarget
    {
        public string SiteCode { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public int Month { get; set; } = 0;
        public int Year { get; set; } = 0;
        public decimal TargetSales { get; set; } = 0;
        public decimal TargetKnownLossPercent { get; set; } = 0;
        public decimal TargetKnownLossValue { get; set; } = 0;
        public decimal TargetUnknownLossPercent { get; set; } = 0;
        public decimal TargetUnknownLossValue { get; set; } = 0;
        public string DalkotCode { get; set; } = string.Empty;
        public string DalkotName { get; set; } = string.Empty;
        public string RMName { get; set; } = string.Empty;
        public string KorwilName { get; set; } = string.Empty;
        public string DCLogName { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDatetime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}

namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSScaleTracking
    {
        public string ReceiveTrackingId { get; set; } = string.Empty;
        public string ReceiveScaleId { get; set; } = string.Empty;
        public string TrailerId { get; set; } = string.Empty;
        public string SentJson { get; set; } = string.Empty;
        public string RespondJson { get; set; } = string.Empty;
        public string AuditUserName { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
    }
}

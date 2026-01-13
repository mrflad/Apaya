namespace SupplyChainApplication.Shared.MainModel.AutoWave
{
    public class AutoWaveDetailSplitTracking
    {
        public string TrackingId { get; set; } = string.Empty;

        public string AutoWaveDetailSplitId { get; set; } = string.Empty;

        public string? TrackingType { get; set; }

        public string? SentJson { get; set; }

        public string? RespondJson { get; set; }

        public bool? IsSuccess { get; set; }

        public string? AuditUserName { get; set; }

        public DateTime? AuditDateTime { get; set; }

        public char? AuditActivity { get; set; }
    }

}

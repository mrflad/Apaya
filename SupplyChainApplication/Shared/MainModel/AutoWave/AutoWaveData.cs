namespace SupplyChainApplication.Shared.MainModel.AutoWave
{
    public class AutoWaveData
    {
        public AutoWaveHeader AutoWaveHeader { get; set; } = new();
        public List<AutoWaveDetailSplitTracking> AutoWaveHeaderTracking { get; set; } = new();
        public List<AutoWaveHeaderFilter> AutoWaveHeaderFilter { get; set; } = new();
        public List<AutoWaveDetail> AutoWaveDetail { get; set; } = new();
        public List<AutoWaveDetailSplit> AutoWaveDetailSplit { get; set; } = new();
        public List<AutoWaveDetailSplitTracking> AutoWaveDetailSplitTracking { get; set; } = new();
        public string AuditActivity { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;

    }
}

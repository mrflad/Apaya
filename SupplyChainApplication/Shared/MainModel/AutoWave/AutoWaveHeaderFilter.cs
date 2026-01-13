namespace SupplyChainApplication.Shared.MainModel.AutoWave
{
    public class AutoWaveHeaderFilter
    {
        public string AutoWaveFilterId { get; set; } = string.Empty;

        public string AutoWaveHeaderId { get; set; } = string.Empty;

        public string FilterType { get; set; } = string.Empty;

        public string FilterValue { get; set; } = string.Empty;

        public string AuditUserName { get; set; } = string.Empty;

        public DateTime AuditDateTime { get; set; } = DateTime.Now;

        public string AuditActivity { get; set; } = "I";
    }
}

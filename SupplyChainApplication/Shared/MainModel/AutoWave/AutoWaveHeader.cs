namespace SupplyChainApplication.Shared.MainModel.AutoWave
{
    public class AutoWaveHeader
    {
        public string AutoWaveHeaderId { get; set; } = string.Empty;
        public string IdCode { get; set; } = string.Empty;
        public string InternalLaunchNum { get; set; } = string.Empty;

        public string LocationCode { get; set; } = string.Empty;

        public string LocationName { get; set; } = string.Empty;
        public int Type { get; set; } = 0;

        public int IdStatus { get; set; } = 0;
        public string Remark { get; set; } = string.Empty;
        public string WaveType { get; set; } = string.Empty;

        public string AuditUserName { get; set; } = string.Empty;

        public DateTime AuditDateTime { get; set; } = DateTime.Now;

        public string AuditActivity { get; set; } = "I";
    }

}

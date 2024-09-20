namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class HistoryInitialWithStatus
    {
        public int IdHistoryWave { get; set; }
        public int IdStatus { get; set; }
        public string StatusName { get; set; }
        public string Initial { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
    }
}

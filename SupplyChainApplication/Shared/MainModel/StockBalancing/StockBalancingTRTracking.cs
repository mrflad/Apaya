namespace SupplyChainApplication.Shared.MainModel.StockBalancing
{
    public class StockBalancingTRTracking
    {
        public int Id { get; set; } = 0;
        public string DocumentNo { get; set; } = string.Empty;
        public string SentRequest { get; set; } = string.Empty;
        public string RespondRequest { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
    }
}

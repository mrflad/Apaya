namespace SupplyChainApplication.Shared.MainModel.StockBalancing
{
    public class StockBalancingV2Header
    {
        public int StockBalancingHeaderId { get; set; } = 0;

        public string IdCode { get; set; } = string.Empty;

        public DateTime? RepsysDate { get; set; } = null;

        public string CategoryCode { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string AuditUsername { get; set; } = string.Empty;

        public DateTime AuditDatetime { get; set; } = DateTime.Now;

        public string AuditActivity { get; set; } = string.Empty;

        public int PageNumber { get; set; } = 0;

        public string Condition { get; set; } = string.Empty;
    }
}

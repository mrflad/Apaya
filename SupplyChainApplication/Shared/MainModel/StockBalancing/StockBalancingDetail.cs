namespace SupplyChainApplication.Shared.MainModel.StockBalancing
{
    public class StockBalancingDetail
    {
        public int StockBalancingDetailId { get; set; } = 0;
        public int StockBalancingHeaderId { get; set; } = 0;
        public string ItemNo { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public decimal Qty { get; set; } = 0;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDatetime { get; set; } = DateTime.MinValue;
        public string AuditActivity { get; set; } = string.Empty;   
    }
}

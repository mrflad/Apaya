namespace SupplyChainApplication.Shared.MainModel.StockBalancing
{
    public class StockBalancingV2HeaderStoreDetail
    {
        public int DetailStoreId { get; set; } = 0;
        public int? HeaderStoreId { get; set; } = null;
        public string ItemNo { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public decimal Qty { get; set; } = 0;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDatetime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
    }
}

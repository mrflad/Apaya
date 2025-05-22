namespace SupplyChainApplication.Shared.MainModel.StockBalancing
{
    public class StockBalancingMasterItem
    {
        public int Id { get; set; } = 0;

        public string ItemNo { get; set; } = string.Empty;

        public string ItemName { get; set; } = string.Empty;

        public string UOM { get; set; } = string.Empty;

        public string AuditUsername { get; set; } = string.Empty;

        public DateTime AuditDatetime { get; set; } = DateTime.MinValue;

        public string AuditActivity { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}

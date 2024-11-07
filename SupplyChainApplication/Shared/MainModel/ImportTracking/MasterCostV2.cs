namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class MasterCostV2
    {
        public int Id { get; set; } = 0;
        public int IdArea { get; set; } = 0;
        public int IdCurrency { get; set; } = 0;
        public int TypeContainer { get; set; } = 0;
        public string CostName { get; set; } = string.Empty;
        public decimal CostValue { get; set; } = 0;

    }
}

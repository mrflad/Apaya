namespace SupplyChainApplication.Shared.MainModel.StockBalancing
{
    public class StockBalancingV2Param
    {
        public decimal Percentage { get; set; } = 0;
        public string SiteExcOver { get; set; } = string.Empty;
        public string SiteExcMinus { get; set; } = string.Empty;
        public string OrderDay { get; set; } = string.Empty;
        public List<StockBalancingV2Item> StockBalancingV2Item { get; set; } = new();

    }
}

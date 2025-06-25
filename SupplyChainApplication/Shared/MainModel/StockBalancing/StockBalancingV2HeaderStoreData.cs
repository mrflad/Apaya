namespace SupplyChainApplication.Shared.MainModel.StockBalancing
{
    public class StockBalancingV2HeaderStoreData
    {
        public List<StockBalancingV2HeaderStore> StockBalancingV2HeaderStore { get; set; } = new();
        public List<StockBalancingV2HeaderStoreDetail> StockBalancingV2HeaderStoreDetail { get; set; } = new();
        public StockBalancingV2Header StockBalancingV2Header { get; set; } = new();
    }
}

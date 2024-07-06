namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockHeaderTR
    {
        public int Id { get; set; } = 0;
        public int CrossDockHeaderId { get; set; } = 0;
        public string NoTR { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Qty { get; set; } = 0;
        public decimal CostAmount { get; set; } = 0;
    }
}
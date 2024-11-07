namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPODetailV2
    {
        public int LineNo { get; set; } = 0;
        public int LineType { get; set; } = 0;
        public string Id { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public decimal Quantity { get; set; } = 0;
        public string UnitofMeasureCode { get; set; } = string.Empty;
        public bool ItemBonus { get; set; } = false;
        public decimal Price { get; set; } = 0;
        public int Discount { get; set; } = 0;
        public string LotNo { get; set; } = string.Empty;
        public int NPLineNo { get; set; } = 0;
        public string NPNo { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool ExcludePrint { get; set; } = false;
    }
}

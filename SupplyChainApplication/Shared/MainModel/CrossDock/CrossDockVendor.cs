namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockVendor
    {
        public string IdVendor { get; set; } = string.Empty;
        public string OriginalIdVendor { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public int Type { get; set; } = 0;
        public decimal? Discount { get; set; }
    }
}

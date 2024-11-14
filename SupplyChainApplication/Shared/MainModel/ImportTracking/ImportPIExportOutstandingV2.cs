namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIExportOutstandingV2
    {
        public string IdCode { get; set; } = string.Empty;
        public string IdVendor { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string IdSite { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public string PlanETA { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ItemMasterBrand { get; set; } = string.Empty;
        public string IdItem { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public decimal Qty { get; set; } = 0;
    }
}

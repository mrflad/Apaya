namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockDownloadData
    {
        public string IdCode { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string FromSiteName { get; set; } = string.Empty;
        public string ToSiteName { get; set; } = string.Empty;
        public string NoLMVendor { get; set; } = string.Empty;
        public int TotalKoli { get; set; } = 0;
        public int TotalDocument { get; set; } = 0;
        public DateTime CreateDate { get; set; } = DateTime.MinValue;
        public string FromSiteNameTransit { get; set; } = string.Empty;
        public string ToSiteNameTransit { get; set; } = string.Empty;
        public string NoLM { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? ProcessSent { get; set; } = DateTime.MinValue;
        public string EndStatus { get; set; } = string.Empty;
    }
}

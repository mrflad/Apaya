namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportRequestVendorV2
    {
        public string Condition { get; set; } = string.Empty;
        public int PageIndex { get; set; } = 0;
        public int PageSize { get; set; } = 0;
        public string SortField { get; set; } = string.Empty;
        public string SortMethod { get; set; } = string.Empty;
    }
}

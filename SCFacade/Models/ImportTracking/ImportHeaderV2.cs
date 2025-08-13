namespace SCFacade.Models.ImportTracking
{
    public class ImportHeaderV2
    {
        public int Id { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public string IdVendor { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string IdSite { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public string PlanETA { get; set; } = string.Empty;
        public DateTime? DP { get; set; }
        public DateTime? Payment { get; set; }
        public int days { get; set; }
    }
}

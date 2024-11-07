namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIExportV2
    {
        public int Id { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string PlanETA { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string InvoiceDate { get; set; } = string.Empty;
        public string Incoterm { get; set; } = string.Empty;
        public int SizeContainer { get; set; } = 0;
        public int TotalContainer { get; set; } = 0;
        public string ContainerType { get; set; } = string.Empty;
        public string EBSCIC { get; set; } = string.Empty;
        public string DeliveryTime { get; set; } = string.Empty;
        public string TermOfPayment { get; set; } = string.Empty;
        public string PortOfLoading { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime? ETD { get; set; } = null;
        public DateTime? ETA { get; set; } = null;
        public DateTime? DP { get; set; } = null;
        public DateTime? Payment { get; set; } = null;
        public DateTime? StartDate { get; set; } = null;
        public DateTime? LastDate { get; set; } = null;
        public int TotalDays { get; set; } = 0;
    }
}

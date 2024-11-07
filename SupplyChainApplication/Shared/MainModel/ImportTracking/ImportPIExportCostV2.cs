namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIExportCostV2
    {
        public string IdCode { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string MasterBrand { get; set; } = string.Empty;
        public string CategoryNameMasterBrand { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string InvoiceAmount { get; set; } = string.Empty;
        public decimal OtherPICost { get; set; } = 0;
        public string Incoterm { get; set; } = string.Empty;
        public string SizeContainer { get; set; } = string.Empty;
        public decimal TotalContainer { get; set; } = 0;
        public string ContainerType { get; set; } = string.Empty;
        public string EBSCIC { get; set; } = string.Empty;
        public string DeliveryTime { get; set; } = string.Empty;
        public string TermOfPayment { get; set; } = string.Empty;
        public string PortOfLoading { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
    }
}

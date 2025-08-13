namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIHeaderV2
    {
        public int Id { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public int Type { get; set; } = 0;
        public int IdCurrency { get; set; } = 0;
        public string IdVendor { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string IdSite { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string InvoiceDate { get; set; } = string.Empty;
        public string SellerTelp { get; set; } = string.Empty;
        public string SellerSalesPerson { get; set; } = string.Empty;
        public decimal FreightCost { get; set; } = 0;
        public decimal ExtraFreightCost { get; set; } = 0;
        public string RowMD1 { get; set; } = string.Empty;
        public decimal RowMD1Value { get; set; } = 0;
        public string RowMD2 { get; set; } = string.Empty;
        public decimal RowMD2Value { get; set; } = 0;
        public string RowMD3 { get; set; } = string.Empty;
        public decimal RowMD3Value { get; set; } = 0;
        public DateTime DP { get; set; }
        public DateTime Payment { get; set; }
        public string PlanETA { get; set; } = string.Empty;
        public int days { get; set; }

    }
}

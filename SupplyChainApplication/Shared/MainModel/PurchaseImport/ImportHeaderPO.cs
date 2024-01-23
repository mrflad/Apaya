namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportHeaderPO
    {
        public int Id { get; set; } = 0;
        public int IdImportHeader { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public int IdFile { get; set; } = 0;
        public string FileName { get; set; } = string.Empty;
        public int IdFileImage1 { get; set; } = 0;
        public string FileNameImage1 { get; set; } = string.Empty;
        public int IdFileImage2 { get; set; } = 0;
        public string FileNameImage2 { get; set; } = string.Empty;
        public string IdVendor { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public int Status { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public int IdSite { get; set; } = 0;
        public string SiteName { get; set; } = string.Empty;
        //public string CategoryName { get; set; } = string.Empty;
        //public string SubCategoryName { get; set; } = string.Empty;
        //public string FunctionName { get; set; } = string.Empty;
        //public string SubFunctionName { get; set; } = string.Empty;
        //public string MasterbrandName { get; set; } = string.Empty;
        //public string BrandName { get; set; } = string.Empty;
        public string PONumber { get; set; } = string.Empty;
        public DateTime PODate { get; set; }
        //public string LeadTimeSupplier { get; set; } = string.Empty;
        //public string LeadTimeTolerance { get; set; } = string.Empty;
        //public int AgedPO { get; set; } = 0;

        public int Kurs { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public decimal TotalQtyPO { get; set; } = 0;
        public string Remark { get; set; } = string.Empty;

    }
}

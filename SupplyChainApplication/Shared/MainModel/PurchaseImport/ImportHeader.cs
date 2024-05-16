namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportHeader
    {
        public int Id { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public int IdFile { get; set; } = 0;
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string IdCategory { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string IdVendor { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string PlanETA { get; set; } = string.Empty;
        public int IdSite { get; set; } = 0;
        public string SiteName { get; set; } = string.Empty;
        public int Status { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public DateTime CreateDate { get; set; } = DateTime.MinValue;
        public string CreateBy { get; set; } = string.Empty;
        public DateTime ApproveDate { get; set; } = DateTime.MinValue;
        public string ApproveBy { get; set; } = string.Empty;
        public DateTime ReviseDate { get; set; } = DateTime.MinValue;
        public string ReviseBy { get; set; } = string.Empty;
        public DateTime? RejectDate { get; set; } = DateTime.MinValue;
        public string RejectBy { get; set; } = string.Empty;
        public decimal TotalQtyPO { get; set; } = 0;
        public decimal TotalCBM { get; set; } = 0;
        public DateTime SumbitFinanceDate { get; set; } = DateTime.MinValue;
        public DateTime Payment { get; set; } = DateTime.MinValue;
        public DateTime ETD { get; set; } = DateTime.MinValue;
        public DateTime ETA { get; set; } = DateTime.MinValue;
        public string Remark { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string PONumber { get; set; } = string.Empty;

    }
}

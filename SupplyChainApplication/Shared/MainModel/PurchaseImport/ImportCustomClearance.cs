namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportCustomClearance
    {
        public int Id { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public int Type { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public string PINumber { get; set; } = string.Empty;
        public string PONumber { get; set; } = string.Empty;
        public string IdVendor { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public decimal Kurs { get; set; } = 0;
        public string Remark { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }
}

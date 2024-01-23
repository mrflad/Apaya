using SCDA.Models.Stream;
namespace SCDA.Models.PurchaseImport
{
    public class ImportDataSupplierSignature
    {
        public int Id { get; set; } = 0;
        public string? IdVendor { get; set; } = string.Empty;
        public string? VendorName { get; set; } = string.Empty;
        public string? PICName { get; set; } = string.Empty;
        public StreamData Stream { get; set; } = new StreamData();
    }
}

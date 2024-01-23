namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportQuotation
    {
        //public int Id { get; set; } = 0;
        //public int IdItem { get; set; } = 0;
        //public string ItemName { get; set; } = string.Empty;
        //public string IdVendor { get; set; } = string.Empty;
        //public string VendorName { get; set; } = string.Empty;
        //public string Address { get; set } = string.Empty;
        //public string NoTelp { get; set; } = string.Empty;
        //public string UOM { get; set; } = string.Empty;
        //public int QtyPO { get; set; } = 0;

        public List<ImportDetail> ImportDetail { get; set; } = new List<ImportDetail>();
        public ImportHeader ImportHeaders { get; set; } = new ImportHeader();

        public string Address { get; set; } = string.Empty;
        public string NoTelp { get; set; } = string.Empty;


    }
}

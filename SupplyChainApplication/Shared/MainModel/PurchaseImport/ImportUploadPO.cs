namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportUploadPO
    {
        public string IdItem { get; set; } = string.Empty;
        public decimal Qty { get; set; } = 0;
        public string UOM { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;
    }
}

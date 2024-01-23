namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportDataCustomClearance2
    {
        public List<ImportDetailCustomClearance> ImportDetail { get; set; } = new List<ImportDetailCustomClearance>();
        public List<ImportCustomClearance> ImportHeaders { get; set; } = new List<ImportCustomClearance>();
    }
}

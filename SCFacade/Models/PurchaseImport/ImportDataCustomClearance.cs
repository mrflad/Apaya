namespace SCFacade.Models.PurchaseImport
{
    public class ImportDataCustomClearance
    {
        public List<ImportDetailCustomClearance> ImportDetail { get; set; } = new List<ImportDetailCustomClearance>();
        public ImportCustomClearance ImportHeaders { get; set; } = new ImportCustomClearance();
    }
}

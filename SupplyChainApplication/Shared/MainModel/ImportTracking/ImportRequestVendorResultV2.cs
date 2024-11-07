namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportRequestVendorResultV2
    {
        public List<ImportVendorV2> Data { get; set; }= new List<ImportVendorV2>();
        public ImportErrorResultV2 ErrorResult { get; set; } = new ImportErrorResultV2();
    }
}

namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPortResultV2
    {
        public List<ImportPortV2> Data { get; set; } = new List<ImportPortV2>();
        public ImportErrorResultV2 ErrorResult { get; set; } = new ImportErrorResultV2();
    }
}

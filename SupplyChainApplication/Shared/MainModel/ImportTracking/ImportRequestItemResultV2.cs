namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportRequestItemResultV2
    {
        public List<ImportItemV2> Data { get; set; }
        public ImportErrorResultV2 ErrorResult { get; set; }
    }
}

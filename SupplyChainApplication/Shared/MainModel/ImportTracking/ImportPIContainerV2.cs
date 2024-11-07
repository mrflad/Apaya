namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIContainerV2
    {
        public int Id { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public int Sizes { get; set; } = 0;
        public int Total { get; set; } = 0;
        public string Type { get; set; } = string.Empty;
    }
}

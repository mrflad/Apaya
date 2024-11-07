namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportDataV2
    {
        public ImportHeaderV2 ImportHeader { get; set; } = new ImportHeaderV2();
        public List<ImportDetailV2> ImportDetail { get; set; } = new List<ImportDetailV2>();
        public ImportFileV2 ImportFile { get; set; } = new ImportFileV2();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
        public string IdStatusRequest { get; set; } = string.Empty;

    }
}

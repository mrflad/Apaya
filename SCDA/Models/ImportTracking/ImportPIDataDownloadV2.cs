namespace SCDA.Models.ImportTracking
{
    public class ImportPIDataDownloadV2
    {
        public ImportPIHeaderV2Param ImportPIHeaderDownload { get; set; } = new ImportPIHeaderV2Param();
        public List<DataFull> ImportPIHeaderDownloadDetail { get; set; } = new List<DataFull>();

    }
}

namespace SCFacade.Models.ImportTracking
{
    public class ImportPortResultV2
    {
        public List<ImportPortV2> Data { get; set; }
        public ImportErrorResultV2 ErrorResult { get; set; }
    }
}

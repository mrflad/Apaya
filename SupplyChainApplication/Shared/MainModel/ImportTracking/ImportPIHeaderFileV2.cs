namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIHeaderFileV2
    {
        public int Id { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string Extension { get; set; } = string.Empty;
        public int Size { get; set; } = 0;
        public byte[] fileContent { get; set; } = new byte[0];
    }
}

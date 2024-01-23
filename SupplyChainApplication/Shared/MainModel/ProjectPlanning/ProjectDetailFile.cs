namespace SupplyChainApplication.Shared.MainModel.ProjectPlanning
{
    public class ProjectDetailFile
    {
        public int IdFile { get; set; } = 0;
        public int IdProjectDetail { get; set; } = 0;
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; } = 0;
        public byte[]? fileContent { get; set; } = new byte[0];
    }
}

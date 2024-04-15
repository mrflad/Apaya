namespace SCFacade.Models.Monitoring
{
    public class FileMonitoringDetail
    {
        public int Id { get; set; }
        public int IdDetailMonitoring { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string FilePath { get; set; }
        public string Extention { get; set; }
        public int Size { get; set; }
    }
}

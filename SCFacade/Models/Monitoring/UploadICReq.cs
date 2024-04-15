namespace SCFacade.Models.Monitoring
{
    public class UploadICReq
    {
        public string to { get; set; }
        public Header Headers { get; set; } = new Header();
        public List<Detail> Details { get; set; } = new List<Detail>();
        public List<FileMonitoring> FileMonitorings { get; set; } = new List<FileMonitoring>();
        public byte[] Data { get; set; } = new byte[0];
    }
}

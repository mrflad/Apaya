namespace SCFacade.Models.Monitoring
{
    public class UpdateMDReq
    {
        public Header Headers { get; set; } = new Header();
        public List<Detail> Details { get; set; } = new List<Detail>();
        public List<FileMonitoringDetail> FileMonitoringDetails { get; set; } = new List<FileMonitoringDetail>();
        public byte[]? fileContent { get; set; } = new byte[0];
    }
}

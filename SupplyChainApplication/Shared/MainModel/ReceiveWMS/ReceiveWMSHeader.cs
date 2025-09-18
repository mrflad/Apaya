namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSHeader
    {
        public string ReceiveHeaderId { get; set; } = string.Empty;
        public string TrailerId { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public string SourceId { get; set; } = string.Empty;
        public string SourceName { get; set; } = string.Empty;
        public int Status { get; set; } = 0;
        public string AuditUserName { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}

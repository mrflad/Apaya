namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIHeaderTrackingV2
    {
        public int Id { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public int IdStatus { get; set; } = 0;
        public string Remark { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
    }
}

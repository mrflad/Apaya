namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIHeaderETDV2
    {
        public int Id { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public DateTime ValueDate { get; set; }
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; }
    }
}

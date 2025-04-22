namespace SupplyChainApplication.Shared.MainModel.Shrinkage
{
    public class ShrinkageMasterRM
    {
        public string RMName { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDatetime { get; set; } = DateTime.MinValue;
        public string AuditActivity { get; set; } = string.Empty;
    }
}

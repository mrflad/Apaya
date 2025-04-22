namespace SupplyChainApplication.Shared.MainModel.Shrinkage
{
    public class ShrinkageMasterMonth
    {
        public int Month { get; set; } = 0;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDatetime { get; set; } = DateTime.MinValue;
        public string AuditActivity { get; set; } = string.Empty;
    }
}

namespace SupplyChainApplication.Shared.MainModel.Shrinkage
{
    public class ShrinkageMasterDalkot
    {
        public string DalkotCode { get; set; } = string.Empty;
        public string DalkotName { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDatetime { get; set; } = DateTime.MinValue;
        public string AuditActivity { get; set; } = string.Empty;
    }

}

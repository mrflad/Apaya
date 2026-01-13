namespace SupplyChainApplication.Shared.MainModel.AutoWave
{
    public class AutoWaveDetailSplit
    {
        public string AutoWaveDetailSplitId { get; set; } = string.Empty;

        public string AutoWaveDetailId { get; set; } = string.Empty;

        public string InternalShipNumOld { get; set; } = string.Empty;

        public string InternalShipNumNew { get; set; } = string.Empty;

        public string InternalShipmentLineNumber { get; set; } = string.Empty;

        public string ItemNo { get; set; } = string.Empty;

        public decimal QtyBase { get; set; } = 0;

        public int IdStatus { get; set; } = 0;

        public string Remark { get; set; } = string.Empty;

        public string AuditUserName { get; set; } = string.Empty;

        public DateTime AuditDateTime { get; set; } = DateTime.Now;

        public string AuditActivity { get; set; } = "I";
    }

}

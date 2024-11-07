namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPOReceivingV2
    {
        public int Identity { get; set; } = 0;
        public string Id { get; set; } = string.Empty;
        public string No { get; set; } = string.Empty;
        public string PostingDate { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ReceivingNo { get; set; } = string.Empty;
        public string ReceivingDate { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.MinValue;

    }
}

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class HistoryRejectPicklistModel
    {
        public int IdHistoryRejectDetailPicklist { get; set; }
        public int? IdDetailPicklist { get; set; }
        public string Reason { get; set; }
        public string AuditUsername { get; set; }
        public DateTime? AuditDateTime { get; set; }
        public char? AuditActivity { get; set; }
    }
}

namespace SCFacade.Models.Monitoring
{
    public class GetMasterStatus
    {
        public int IdStatus { get; set; }
        public string StatusName { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDatetime { get; set; }
        public char AuditActivity { get; set; }
    }
}

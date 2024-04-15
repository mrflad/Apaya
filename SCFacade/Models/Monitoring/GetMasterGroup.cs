namespace SCFacade.Models.Monitoring
{
    public class GetMasterGroup
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDatetime { get; set; }
        public char AuditActivity { get; set; }
    }
}

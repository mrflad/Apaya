namespace SCDA.Models.Monitoring
{
    public class GetProcess
    {
        public int Id { get; set; }
        public int IdDetailMonitoring { get; set; }
        public int IdStatus { get; set; }
        public string Remark { get; set; } = string.Empty;
        public string AuditUsername { get; set; }
        public DateTime AuditDatetime { get; set; }
        public char AuditActivity { get; set; }
        
    }
}

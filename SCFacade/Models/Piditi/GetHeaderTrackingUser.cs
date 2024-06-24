namespace SCFacade.Models.Piditi
{
    public class GetHeaderTrackingUser
    {
        public int? IdHeaderTrackingUser { get; set; }
        public string store { get; set; }
        public string externalDocumentNo { get; set; }
        public string AuditUsername { get; set; }
        public string AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
    }
}

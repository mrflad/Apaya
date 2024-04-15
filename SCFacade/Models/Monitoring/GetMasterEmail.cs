namespace SCFacade.Models.Monitoring
{
    public class GetMasterEmail
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string EmailName { get; set; }
        public string CategoryName { get; set; }
        public string DivisionName { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDatetime { get; set; }
        public char AuditActivity { get; set; }
    }
}

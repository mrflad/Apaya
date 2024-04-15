namespace SCFacade.Models.Monitoring
{
    public class ReadMonitoring
    {
        public int Id { get; set; }
        public int IdHeaderMonitoring { get; set; }
        public string Name { get; set; }
        public DateTime ReadDate { get; set; }
    }
}

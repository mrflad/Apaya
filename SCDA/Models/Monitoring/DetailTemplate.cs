namespace SCDA.Models.Monitoring
{
    public class DetailTemplate
    {
        public string IdCode { get; set; }
        public int Id { get; set; }
        public int IdHeaderMonitoring { get; set; }
        public int SiteCode { get; set; }
        public string SiteName { get; set; }
        public string Category { get; set; }
        public string MasterBrand { get; set; }
        public string ItemCode { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal Value { get; set; }
        public string Groups { get; set; }
        public string RemarkFromIC { get; set; }
        public string Feedback { get; set; }
        public string FeedbackIC { get; set; }
        public int IdStatus { get; set; }
        public string Reason { get; set; }
    }
}

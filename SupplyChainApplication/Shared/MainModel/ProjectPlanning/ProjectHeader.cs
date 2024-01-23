namespace SupplyChainApplication.Shared.MainModel.ProjectPlanning
{
    public class ProjectHeader
    {
        public int Id { get; set; } = 0;
        public int IdMasterProject { get; set; } = 0;
        public string ProjectName { get; set; } = string.Empty;
        public int IdSite { get; set; } = 0;
        public string SiteName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string IdCode { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public DateTime ProjectStart { get; set; } = DateTime.MinValue;
        public DateTime ProjectEnd { get; set; } = DateTime.MinValue;
        public int Percentage { get; set; } = 0;
        public string Description { get; set; } = string.Empty;
        public string RejectNote { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;

    }
}

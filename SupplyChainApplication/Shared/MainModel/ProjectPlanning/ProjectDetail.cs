namespace SupplyChainApplication.Shared.MainModel.ProjectPlanning
{
    public class ProjectDetail
    {
        public int Id { get; set; } = 0;
        public int IdProjectHeader { get; set; } = 0;
        public int IdProjectTask { get; set; } = 0;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public DateTime DetailDate { get; set; } = DateTime.MinValue;
        public string Description { get; set; } = string.Empty;
        public List<ProjectDetailFile> DetailFiles { get; set; } = new List<ProjectDetailFile>();
    }
}

namespace SupplyChainApplication.Shared.MainModel.ProjectPlanning
{
    public class ProjectData
    {
        public ProjectHeader ProjectHeader { get; set; } = new ProjectHeader();
        public List<ProjectTask> ProjectTask { get; set; } = new List<ProjectTask>();

    }
}

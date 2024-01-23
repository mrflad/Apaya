namespace SupplyChainApplication.Shared.MainModel.ProjectPlanning
{
    public class ProjectTask
    {
        public int Id { get; set; } = 0;
        public int IdMasterTask { get; set; } = 0;
        public string TaskName { get; set; } = string.Empty;
        public int IdProjectHeader { get; set; } = 0;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public DateTime TaskStart { get; set; } = DateTime.MinValue;
        public DateTime TaskEnd { get; set; } = DateTime.MinValue;
        public string RespectivePIC { get; set; } = string.Empty;
        public string TaskAssignUser { get; set; } = string.Empty;
        public int Percentage { get; set; } = 0;
        public string Description { get; set; } = string.Empty;
        public DateTime MaxDateUpload { get; set; } = DateTime.MinValue;
        public int TotalDays { get; set; } = 0;
        public string RejectNote { get; set; } = string.Empty;
    }
}

namespace SupplyChainApplication.Shared.MainModel.ProjectPlanning
{
    public class ProjectPagingFilter
    {
        public string Username { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public string Filter { get; set; } = string.Empty;
    }
}

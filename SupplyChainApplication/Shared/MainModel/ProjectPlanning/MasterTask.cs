namespace SupplyChainApplication.Shared.MainModel.ProjectPlanning
{
    public class MasterTask
    {
        public int IdTask { get; set; } = 0;
        public string TaskName { get; set; } = string.Empty;
        public int IdMasterProject { get; set; } = 0;
    }
}

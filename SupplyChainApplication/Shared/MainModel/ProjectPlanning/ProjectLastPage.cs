namespace SupplyChainApplication.Shared.MainModel.ProjectPlanning
{
    public class ProjectLastPage
    {
        public int fuelStockPageActive { get; set; } = 0;
        public int? fuelStockNumberofPages { get; set; } = 0;
        public List<fundReturnFilterValue> advanceFilter { get; set; } = new();
        public string advanceFilterOperandi { get; set; } = string.Empty;
        public int fundReturnPageActive { get; set; } = 0;
        public bool isAdvancedFilterActive { get; set; } = false;

    }

    public class fundReturnFilterValue
    {
        public string type { get; set; } = string.Empty;
        public string value { get; set; } = string.Empty;
    }

}

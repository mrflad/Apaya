namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIOtherCostV2
    {
        public int Id { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public string ValueName { get; set; } = string.Empty;
        public decimal ValueCost { get; set; } = 0;
        public bool PrintTotalPIAmount { get; set; }
        public string PrintText { get; set; } = string.Empty;
    }
}

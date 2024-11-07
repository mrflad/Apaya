namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIHeaderTotalV2
    {
        public int Id { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public decimal SumUOM { get; set; } = 0;
        public decimal SumQty { get; set; } = 0;
        public decimal SumSize { get; set; } = 0;
        public decimal SumUnitPrice { get; set; } = 0;
        public decimal SumPcsBox { get; set; } = 0;
        public decimal SumSqmBox { get; set; } = 0;
        public decimal SumBox { get; set; } = 0;
        public decimal SumNetWeight { get; set; } = 0;
        public decimal SumGrossWeight { get; set; } = 0;
        public decimal SumTotalPcs { get; set; } = 0;
        public decimal SumTotalSqm { get; set; } = 0;
        public decimal SumTotalNetWeight { get; set; } = 0;
        public decimal SumTotalGrossWeight { get; set; } = 0;
        public decimal SumTotalAmount { get; set; } = 0;
        public decimal SumGrandTotal { get; set; } = 0;

    }
}

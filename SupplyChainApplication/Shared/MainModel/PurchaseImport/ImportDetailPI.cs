using System.Numerics;

namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportDetailPI
    {
        public int Id { get; set; } = 0;
        public int IdPIHeader { get; set; } = 0;
        public string IdItem { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public string HSCode { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; } = 0;
        public decimal CartonBox { get; set; } = 0;
        public decimal PcsBox { get; set; } = 0;
        public decimal SqmBox { get; set; } = 0;
        public decimal Qty { get; set; } = 0;
        public decimal NetWeight { get; set; } = 0;
        public decimal GrossWeight { get; set; } = 0;
        public decimal TotalNetWeight { get; set; } = 0;
        public decimal TotalGrossWeight { get; set; } = 0;
        public decimal TotalPcs { get; set; } = 0;
        public decimal TotalSqm { get; set; } = 0;
        public decimal Amount { get; set; } = 0;
        public decimal QtyIC { get; set; } = 0;
    }
}

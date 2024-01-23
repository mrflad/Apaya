using System.Numerics;

namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportDetailPO
    {
        public int Id { get; set; } = 0;
        public int IdPOHeader { get; set; } = 0;
        public string IdItem { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public decimal Qty { get; set; } = 0;
        public string UOM { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; } = 0;
        public decimal Amount { get; set; } = 0;
        public decimal DirectUnitCost { get; set; } = 0;
        public string VAT { get; set; } = string.Empty;
        public decimal AmountExclVAT { get; set; } = 0;
        public decimal QtyPI { get; set; } = 0;
    }
}

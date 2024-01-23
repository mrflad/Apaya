using System.Numerics;

namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportDetail
    {
        public int Id { get; set; } = 0;
        public int IdImportHeader { get; set; } = 0;
        public string ItemMasterBrand { get; set; } = string.Empty;
        public string IdItem { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public decimal QtyPO { get; set; } = 0;
        public decimal QtyRevise { get; set; } = 0;
        public decimal MaxStock { get; set; } = 0;
        public decimal StockOnHand { get; set; } = 0;
        public decimal OutstandingPO { get; set; } = 0;
        public decimal OutstandingTR { get; set; } = 0;
        public decimal OutstandingTO { get; set; } = 0;
        public decimal Cubage { get; set; } = 0;
    }
}

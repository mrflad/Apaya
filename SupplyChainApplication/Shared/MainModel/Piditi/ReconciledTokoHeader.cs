namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class ReconciledTokoHeader
    {
        public int IdHeaderPicklist { get; set; }
        public int IdDetailPicklist { get; set; }

        public string Initial { get; set; }
        public string WaveNumber { get; set; }
        public string NoKoli { get; set; }

        public string ToSiteName { get; set; }
        public string ItemNo { get; set; }
        public string InternalShipmentNumber { get; set; }
        public int OriginalTotalQtyPicklist { get; set; }
        public int AdjustedQtyPicklist { get; set; } = 0;
        public int Diferent { get; set; }
        public int TotalQtyBarangRusak { get; set; } = 0;
        public string Lottable2 { get; set; }
        public string Description { get; set; }
        public string UOM { get; set; }
        public string StatusName { get; set; }
        public char AuditActivity { get; set; }
        public string ShipmentId { get; set; }
        public int IdStatusApproved { get; set; }
        public bool IsBalanced { get; set; }
    }

}

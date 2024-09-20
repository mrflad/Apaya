namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class ReconciledDC
    {

        public int IdHeaderPicklist { get; set; }
        public int IdDetailPicklist { get; set; }
        public string Initial { get; set; }
        public string WaveNumber { get; set; }
        public int ToSiteId { get; set; }
        public string ToSiteName { get; set; }
        public string ItemNo { get; set; }
        public string InternalShipmentNumber { get; set; }
        public int OriginalTotalQtyPicklist { get; set; }

        public int IdStatus { get; set; }
        public int AdjustedQtyPicklist { get; set; } = 0;
        public int Diferent { get; set; }
        public string Lottable2 { get; set; }
        public string Description { get; set; }
        public string UOM { get; set; }
        public string TypeTr { get; set; }
        public string StatusName { get; set; }
        public string AuditActivity { get; set; }
        public string ShipmentId { get; set; }
        public bool IsBalanced { get; set; }
        public string NoContainer { get; set; } = string.Empty;
        public string NoContainerExcISN { get; set; } = string.Empty;
        public string StatusScaleDC { get; set; } = string.Empty;

    }

}

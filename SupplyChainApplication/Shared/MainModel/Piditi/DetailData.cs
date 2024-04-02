namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class DetailData
    {
        public int IdDetailDataDC { get; set; }
        public int? IdHeaderDataDc { get; set; }
        public string NoKoli { get; set; }

        
        public string ItemNo { get; set; }
        public string StatusName { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public decimal TotalQty { get; set; }
        public string AuditUsername { get; set; }
        public DateTime? AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
        public string Initial { get; set; }
        public string NoContainer { get; set; } = string.Empty;
    }

}

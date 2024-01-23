namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetDetailDataDC
    {
        public int IdDetailDataDC { get; set; }
        public int IdHeaderDataDc { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public int TotalQty { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
    }
}

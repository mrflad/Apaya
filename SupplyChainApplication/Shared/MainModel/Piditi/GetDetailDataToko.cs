namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetDetailDataToko
    {
        public int IdDetailDataToko { get; set; }
        public int IdHeaderDataToko { get; set; }
        public string ItemNo { get; set; }
        public string Barcode { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public int TotalQty { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
    }

}

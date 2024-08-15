namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class DataByInitialAndItemNo
    {
        public int IdHeaderDataToko { get; set; }

        public int IdDetailDataToko { get; set; }
        public string Initial { get; set; }
        public string ItemNo { get; set; }
        public string StatusName { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public decimal TotalQty { get; set; }
        public string tanggalkadaluarsa { get; set; }
        public string KeteranganBarang { get; set; }
        public string Remark { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
    }
}

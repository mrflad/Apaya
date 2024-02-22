namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class Item
    {
        public int IdItem { get; set; }
        public string ItemNo { get; set; }
        public string ItemName { get; set; }
        public string Barcode { get; set; }
        public string AuditUsername { get; set; }
        public DateTime? AuditDateTime { get; set; }
        public char? AuditActivity { get; set; }
    }
}

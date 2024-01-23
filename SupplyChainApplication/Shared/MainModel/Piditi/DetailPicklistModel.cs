namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class DetailPicklistModel
    {
        public int IdDetailPicklist { get; set; }
        public int IdHeaderPicklist { get; set; }
        public decimal IdItem { get; set; }
        public decimal InternalShipmentNumber { get; set; }
        public decimal ItemNo { get; set; }
        public string Description { get; set; }
        public string Lottable2 { get; set; }
        public int TotalQty { get; set; }
        public string UOM { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDateTime { get; set; }
        public char AuditActivity { get; set; }
    }
}

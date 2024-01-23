
namespace SupplyChainApplication.Shared.MainModel.Piditi
{
   public class HistoryEditPicklistModel
{
    public int IdHistoryEditPicklist { get; set; }
    public int? IdDetailPicklist { get; set; }
    public string QtyOld { get; set; }
    public string QtyNew { get; set; }
    public string Reason { get; set; }
    public string AuditUsername { get; set; }
    public DateTime? AuditDateTime { get; set; }
    public char? AuditActivity { get; set; }
}

}

namespace SCFacade.Models.Piditi
{
    public class PicklistDetailUpdateModel
    {
        public int IdDetailPicklist { get; set; }
        public decimal NewTotalQty { get; set; }
        public string Reasonnya { get; set; }
        public string AuditUsername { get; set; }
        public char AuditActivity { get; set; }
    }

}

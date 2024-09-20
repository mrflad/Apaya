namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetHeaderPicklistToko
    {
        public int IdHeaderPicklist { get; set; }
        public string IdStatus { get; set; }
        public decimal WaveNumber { get; set; }
        public decimal ToSiteId { get; set; }
        public string ToSiteName { get; set; }
        public string StatusName { get; set; }
        public decimal DepartureSite { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; }

        public string Initial { get; set; }

        public bool IsBalanced { get; set; }


    }
}

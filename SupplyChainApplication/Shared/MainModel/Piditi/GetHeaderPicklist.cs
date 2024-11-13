namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetHeaderPicklist
    {
        public int IdHeaderPicklist { get; set; }
        public int IdStatus { get; set; }

        public string StatusName { get; set; }

        public string Initial { get; set; }


        public Int32 DepartureSite { get; set; }
        public int ToSiteId { get; set; }
        public string ToSiteName { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; }

        public string WaveNumber { get; set; } = string.Empty;
        public bool IsBalanced { get; set; }
        public int days { get; set; }
    }
}

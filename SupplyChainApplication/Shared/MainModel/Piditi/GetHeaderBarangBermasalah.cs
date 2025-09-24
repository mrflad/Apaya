namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetHeaderBarangBermasalah
    {
        public int IdHeaderPicklist { get; set; }
        public string IdStatus { get; set; }
        public string WaveNumber { get; set; }
        public string ToSiteId { get; set; }
        public string ToSiteName { get; set; }
        public string StatusName { get; set; }
        public string NomorBA { get; set; }
        public string NoLM { get; set; }
        public string DepartureSite { get; set; }
        public string IdStatusReject { get; set; }
        public int IdStatusRead { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
        public string Initial { get; set; } = string.Empty;
        public int days { get; set; }
        public string DataSource { get; set; } = string.Empty;
        public string NoBAAutoTR { get; set; } = string.Empty;
    }
}

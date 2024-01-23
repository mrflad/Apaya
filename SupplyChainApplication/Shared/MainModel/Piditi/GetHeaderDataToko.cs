namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetHeaderDataToko
    {
        public int IdHeaderDataToko { get; set; }
        public int IdHeaderDataDc { get; set; }
        public string NoKoli { get; set; }
        public decimal DepartureSite { get; set; }
        public string DepartureSiteName { get; set; }
        public int WaveNumber { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
    }

}

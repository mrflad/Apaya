namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetHeaderDataDC
    {
        public int IdHeaderDataDc { get; set; }
        public int IdHeaderPicklist { get; set; }
        public int IdStatus { get; set; }
        public string NoKoli { get; set; }
        public decimal DepartureSite { get; set; }
        public string WaveNumber { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
    }
}

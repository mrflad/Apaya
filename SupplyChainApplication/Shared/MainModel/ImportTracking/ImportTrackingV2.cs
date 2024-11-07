namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportTrackingV2
    {
        public int Id { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public string remark { get; set; } = string.Empty;
        public DateTime ProcessDate { get; set; }
        public string ProcessBy { get; set; } = string.Empty;

    }
}

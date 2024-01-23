namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportTracking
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

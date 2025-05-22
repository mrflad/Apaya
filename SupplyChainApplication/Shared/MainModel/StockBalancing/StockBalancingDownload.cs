namespace SupplyChainApplication.Shared.MainModel.StockBalancing
{
    public class StockBalancingDownload
    {

        public string DocumentNo { get; set; } = string.Empty;

        public DateTime RepsysDate { get; set; } = DateTime.MinValue;

        public string FromSiteId { get; set; } = string.Empty;

        public string? FromSiteName { get; set; } = string.Empty;

        public string ToSiteId { get; set; } = string.Empty;

        public string ToSiteName { get; set; } = string.Empty;

        public string CategoryCode { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string TRNo { get; set; } = string.Empty;

        public int Status { get; set; } = 0;

        public string ItemNo { get; set; } = string.Empty;

        public string ItemName { get; set; } = string.Empty;

        public string UOM { get; set; } = string.Empty;

        public decimal Qty { get; set; } = 0;


    }
}

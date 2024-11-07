namespace SCFacade.Models.ImportTracking
{
    public class PurchaseHeader
    {
        public string No { get; set; } = string.Empty;
    }

    public class PurchaseHeaderRoot
    {
        public List<PurchaseHeader> PurchaseHeader { get; set; } = new List<PurchaseHeader>();
    }

    public class PurchaseOrderReceiving
    {
        public string No { get; set; } = string.Empty;
        public string PostingDate { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ReceivingNo { get; set; } = string.Empty;
        public string ReceivingDate { get; set; } = string.Empty;
    }

    public class PurchaseOrderReceivingRoot
    {
        public List<PurchaseOrderReceiving> PurchaseOrderReceiving { get; set; } = new List<PurchaseOrderReceiving>();
    }

}

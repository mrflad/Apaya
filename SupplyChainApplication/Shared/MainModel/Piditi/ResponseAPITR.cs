namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class Root
    {
        public Data Data { get; set; }
        public RootErrorResult ErrorResult { get; set; }  // ErrorResult yang berbeda di Root
    }

    public class Data
    {
        public PO PO { get; set; }
        public TR TR { get; set; }
    }

    public class PO
    {
        public List<object> Data { get; set; }
        public POErrorResult ErrorResult { get; set; }  // ErrorResult yang berbeda di PO
    }

    public class TR
    {
        public List<TRDataItem> Data { get; set; }
        public TRErrorResult ErrorResult { get; set; }  // ErrorResult yang berbeda di TR
    }

    public class TRDataItem
    {
        public string Data { get; set; }
        public TRItemErrorResult ErrorResult { get; set; }  // ErrorResult yang berbeda di TRDataItem
    }

    public class RootErrorResult
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class POErrorResult
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class TRErrorResult
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class TRItemErrorResult
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}

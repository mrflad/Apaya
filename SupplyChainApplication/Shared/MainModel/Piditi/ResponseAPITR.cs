namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class Root
    {
        public Data Data { get; set; }
        public ErrorResult ErrorResult { get; set; }
    }

    public class Data
    {
        public PO PO { get; set; }
        public TR TR { get; set; }
    }

    public class PO
    {
        public List<object> Data { get; set; }
        public ErrorResult ErrorResult { get; set; }
    }

    public class TR
    {
        public List<object> Data { get; set; }
        public ErrorResult ErrorResult { get; set; }
    }

    public class ErrorResult
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}

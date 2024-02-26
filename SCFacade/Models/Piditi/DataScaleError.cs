namespace SCFacade.Models.Piditi
{
    public class DataScaleError
    {
        public string ErrorCode { get; set; } = string.Empty;
        public int ErrorType { get; set; } = 0;
        public string Message { get; set; } = string.Empty;
        public string AdditionalErrors { get; set; } =  null;
        public string Data { get; set; } = null;
    }
}

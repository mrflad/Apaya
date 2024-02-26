namespace SCFacade.Models.Piditi
{
    public class DataScaleContainerClose
    {
        public string ContainerId { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public decimal SystemWeight { get; set; } = 0;
        public decimal ActualWeight { get; set; } = 0;
        public string DocumentPrinter { get; set; } = string.Empty;
        public string LabelPrinter { get; set; } = string.Empty;
        public string SuccessCode { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DataScaleContainerCloseDetail ConfirmationJson { get; set; } = new DataScaleContainerCloseDetail();
        public string ZeroWeightVerificationMessage { get; set; } = string.Empty;
        public string PutwallLocation { get; set; } = string.Empty;
        public string ContainerInfo { get; set; } = string.Empty;
    }

    public class DataScaleContainerCloseDetail
    {
        public string MessageKey { get; set; } = string.Empty;
        public string MessageText { get; set; } = string.Empty;
        public bool HasShown { get; set; } = false;
    }
}

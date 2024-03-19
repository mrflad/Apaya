namespace SCFacade.Models.Piditi
{
    public class DataScaleResponse
    {
        public string ContainerId { get; set; } = string.Empty;
        public string ContainerType { get; set; } = string.Empty;
        public bool IsNewContainer { get; set; } = false;
        public List<DataScaleContainerDetailResponse> PackingDetails { get; set; } = new List<DataScaleContainerDetailResponse>();
        public bool NewContainerCreated { get; set; } = false;
        public int InternalContainerNum { get; set; } = 0;
        public string PartialError { get; set; } = string.Empty;
    }

    public class DataScaleContainerDetailResponse
    {
        public int InternalLineNum { get; set; } = 0;
        public int InternalShipmentNum { get; set; } = 0;
        public double QuantityToPack { get; set; } = 0;
        public string EnteredItem { get; set; } = string.Empty;
        public double EnteredWeight { get; set; } = 0;
        public string OverPackReasonCode { get; set; } = string.Empty;
        public double OverPackQty { get; set; } = 0;
        public string Error { get; set; } = string.Empty;
       // public string? Lots { get; set; } = null;
        public List<DataScaleContainerDetailResponseLot>? Lots { get; set; } = new List<DataScaleContainerDetailResponseLot>();
        public string? DefaultSerialNumbers { get; set; } = null;
        public string? SelectedSerialNumbers { get; set; } = null;

    }

    public class DataScaleContainerDetailResponseLot
    {

        public string Lot { get; set; } = string.Empty;
        public decimal Quantity { get; set; } = 0;

    }
}

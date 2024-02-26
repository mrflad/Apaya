namespace SCFacade.Models.Piditi
{
    public class DataScaleContainer
    {
        public string ContainerId { get; set; } = string.Empty;
        public string ContainerType { get; set; } = string.Empty;
        public bool IsNewContainer { get; set; } = false;
        public List<DataScaleContainerDetail> PackingDetails { get; set; } = new List<DataScaleContainerDetail>();
        public bool NewContainerCreated { get; set; } = false;
        public int InternalContainerNum { get; set; } = 0;
        public string PartialError { get; set; } = string.Empty;
    }


    public class DataScaleContainerDetail
    {
        public int InternalLineNum { get; set; } = 0;
        public int InternalShipmentNum { get; set; } = 0;
        public int QuantityToPack { get; set; } = 0;
        public string EnteredItem { get; set; } = string.Empty;
        public int EnteredWeight { get; set; } = 0;
        public string OverPackReasonCode { get; set; } = string.Empty;
        public int OverPackQty { get; set; } = 0;
        public string Error { get; set; } = string.Empty;

    }



}

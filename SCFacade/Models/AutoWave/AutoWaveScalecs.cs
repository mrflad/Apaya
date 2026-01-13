namespace SCFacade.Models.AutoWave
{
    public class ShipmentRequest
    {
        public List<ShipmentDetail> ShipmentDetails { get; set; } = new();
    }

    public class ShipmentDetail
    {
        public int InternalShipmentLineNum { get; set; }
        public int SplitQuantity { get; set; }
    }


    public class SplitShipmentResponse
    {
        public string MessageCode { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public SplitShipmentData? SplitShipment { get; set; }
    }

    public class SplitShipmentData
    {
        public string? AccessorialCharge { get; set; }
        public DateTime? ActualDeliveryDateTime { get; set; }
        public DateTime? ActualShipDateTime { get; set; }
        public string? AllocateComplete { get; set; }
        public string? AlternateEmailAddress { get; set; }
        public string? AuthorizedEmplName { get; set; }
        public string? AuthorizedEmplTitle { get; set; }
        public string? BaseFreightCharge { get; set; }
        public string? BolNumAlpha { get; set; }
        public string? Carrier { get; set; }
        public string? CarrierGroup { get; set; }
        public string? CarrierService { get; set; }
        public string? CarrierType { get; set; }
        public string? Company { get; set; }
        public string? Consolidated { get; set; }
        public string? ConsolidationAllowed { get; set; }
        public string? ConsolidationDockLocArea { get; set; }
        public string? ConsolidationDockLocPos { get; set; }
        public string? Containerized { get; set; }
        public DateTime CreationDateTimeStamp { get; set; }
        public string? CreationProcessStamp { get; set; }
        public string? Customer { get; set; }
        public string? CustomerAddress1 { get; set; }
        public string? CustomerAddress2 { get; set; }
        public string? CustomerAddress3 { get; set; }
        public string? CustomerAttentionTo { get; set; }
        public string? CustomerCity { get; set; }
        public string? CustomerCountry { get; set; }
        public string? CustomerEmailAddress { get; set; }
        public string? CustomerFaxNum { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerPhoneNum { get; set; }
        public string? CustomerPostalCode { get; set; }
        public string? CustomerResidentialFlag { get; set; }
        public string? CustomerState { get; set; }
        public string? ErpOrder { get; set; }
        public string? FreightDiscount { get; set; }
        public string? InDeletion { get; set; }
        public string? InternalCarrierNum { get; set; }
        public string? InternalOrderNum { get; set; }
        public string? InternalShipmentNum { get; set; }
        public string? InventoryLoadConfirmed { get; set; }
        public string? LeadingSts { get; set; }
        public DateTime? LeadingStsDate { get; set; }
        public string? LeadingStsFailed { get; set; }
        public string? Locked { get; set; }
        public string? ManuallyEntered { get; set; }
        public string? OrderType { get; set; }
        public DateTime? PlannedShipDate { get; set; }
        public string? Priority { get; set; }
        public string? ProcessType { get; set; }
        public DateTime? ScheduledShipDate { get; set; }
        public string? ShipTo { get; set; }
        public string? ShipToAddress1 { get; set; }
        public string? ShipToAddress2 { get; set; }
        public string? ShipToAddress3 { get; set; }
        public string? ShipToAttentionTo { get; set; }
        public string? ShipToCity { get; set; }
        public string? ShipToCountry { get; set; }
        public string? ShipToEmailAddress { get; set; }
        public string? ShipToFaxNum { get; set; }
        public string? ShipToName { get; set; }
        public string? ShipToPhoneNum { get; set; }
        public string? ShipToPostalCode { get; set; }
        public string? ShipToState { get; set; }
        public string? ShipmentId { get; set; }
        public string? StopSequence { get; set; }
        public string? TotalFreightCharge { get; set; }
        public string? TrailingSts { get; set; }
        public DateTime? TrailingStsDate { get; set; }
        public string? TrailingStsFailed { get; set; }
        public string? UserStamp { get; set; }
        public DateTime DateTimeStamp { get; set; }
    }


    public class CreateWaveRequest
    {
        public string? WaveName { get; set; }

        public string WaveMaster { get; set; } = string.Empty;

        public string? WaveFlow { get; set; }

        public string Warehouse { get; set; } = string.Empty;

        public bool? AutoReleased { get; set; }
    }
    public class CreateWaveResponse
    {
        public int InternalLaunchNum { get; set; }

        public string MessageCode { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }

    public class AddShipmentToWaveRequest
    {
        public List<string> InternalShipmentNums { get; set; } = new();

        public List<int>? FromLaunchNums { get; set; }

        public int InternalLaunchNum { get; set; }

        public bool Transfer { get; set; }
    }

    public class AddShipmentToWaveResponse
    {
        public string MessageCode { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }



}

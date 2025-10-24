using Newtonsoft.Json;

namespace SCFacade.Models.ReceiveWMS
{
    public class SCALEItemUOM
    {
        public decimal ConversionQty { get; set; } = 0;
        public string Description { get; set; } = string.Empty;
        public string DimensionUM { get; set; } = string.Empty;
        public int InternalItemUM { get; set; } = 0;
        public string Item { get; set; } = string.Empty;
        public string QuantityUM { get; set; } = string.Empty;
        public int Sequence { get; set; } = 0;
    }

    public class RespondValiedateCont
    {
        public string ErrorCode { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }


    public class DataScaleAccessTokenResponse
    {
        [JsonProperty("token_type")]
        public string TokenType { get; set; } = string.Empty;

        [JsonProperty("expires_in")]
        public string ExpiresIn { get; set; } = string.Empty;

        [JsonProperty("ext_expires_in")]
        public string ExtExpiresIn { get; set; } = string.Empty;

        [JsonProperty("expires_on")]
        public string ExpiresOn { get; set; } = string.Empty;

        [JsonProperty("not_before")]
        public string NotBefore { get; set; } = string.Empty;

        [JsonProperty("resource")]
        public string Resource { get; set; } = string.Empty;

        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = string.Empty;
    }

    public class Root
    {
        public object PartialError { get; set; }
        public int InternalContNum { get; set; }
        public int ContainerStatus { get; set; }
        public object ContainerType { get; set; }
        public List<CheckinDetailEntity> CheckinDetailEntities { get; set; }
        //public List<ContainerData> CheckedInReceiptContainers { get; set; }
        public List<object> CheckedInReceiptContainers { get; set; }
        public List<object> CheckedInChildContainers { get; set; }
        public int InternalReceiptNum { get; set; }
        public string ReceivingPreferences { get; set; }
        public bool UnunitizeContainersWithNoValidItemBaseUOM { get; set; }
        public object PutawayGroupsResponseEntities { get; set; }
        public object InternalRecContainerNumbers { get; set; }
    }

    public class CheckinDetailEntity
    {
        public int InternalLineNum { get; set; }
        public int Quantity { get; set; }
        public object LocatingRule { get; set; }
        public object ToLocation { get; set; }
        public object DispositionCode { get; set; }
        public object ReasonCode { get; set; }
        public object Error { get; set; }
        public bool SuppressQCCheck { get; set; }
        public bool SuppressVerifyItemUOM { get; set; }
        public List<CheckinContainerEntity> CheckinContainerEntities { get; set; }
        public bool SuppressItemWithNoDM { get; set; }
        public object Uoms { get; set; }
        public object LocInvAttributesId { get; set; }
        public object ItemUms { get; set; }
    }

    public class CheckinContainerEntity
    {
        public object ERPLineNumber { get; set; }
        public int InternalContainerNum { get; set; }
        public int InternalReceiptLineNum { get; set; }
        public bool IncludeInterfaced { get; set; }
        public object Item { get; set; }
        public object ItemDesc { get; set; }
        public object ItemImageUrl { get; set; }
        public object Company { get; set; }
        public int ConvertedLocQty { get; set; }
        public string ConvertedLocUm { get; set; }
        public int Quantity { get; set; }
        public string QuantityUm { get; set; }
        public string LicensePlate { get; set; }
        public object CatchWeightItems { get; set; }
        public object SerialNums { get; set; }
        public object Lot { get; set; }
        public object LotExpiration { get; set; }
        public object InventoryStatus { get; set; }
        public bool Frozen { get; set; }
        public object LotAttributes { get; set; }
        public bool Selected { get; set; }
        public object ReasonCode { get; set; }
        public object DispositionCode { get; set; }
        public object LocatingRule { get; set; }
        public object LocInvAttributesId { get; set; }
        public object ToLocation { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class LocatedContainer
    {
        public int InternalReceiptContainerNum { get; set; }
        public int InternalReceiptNum { get; set; }
        public int ProcessImmediateNeeds { get; set; }
        public bool AdditionalInfoRequired { get; set; }
        public string RecPref { get; set; }
    }

    public class InternalReceipt
    {
        public int InternalReceiptNum { get; set; }
    }

    public class InternalReceiptLine
    {
        public int InternalReceiptLineNum { get; set; }
    }

    public class ReceiptDetail
    {
        //public int InternalReceiptLineNum { get; set; } = 0;
        //public string Company { get; set; } = string.Empty;
        //public DateTime DateTimeStamp { get; set; } = DateTime.Now;
        //public int InternalReceiptNum { get; set; } = 0;
        //public string Item { get; set; } = string.Empty;
        //public string ItemDesc { get; set; } = string.Empty;
        //public string? Lot { get; set; }
        //public decimal OpenQty { get; set; } = 0;
        //public decimal OriginalTotalQuantity { get; set; } = 0;
        //public string ProcessStamp { get; set; } = string.Empty;
        //public int PurchaseOrderDetailId { get; set; } = 0;
        //public string PurchaseOrderId { get; set; } = string.Empty;
        //public int PurchaseOrderLineNumber { get; set; } = 0;
        //public string QuantityUm { get; set; } = string.Empty;
        //public DateTime ReceiptDate { get; set; } = DateTime.Now;
        //public string ReceiptId { get; set; } = string.Empty;
        //public string ShipFrom { get; set; } = string.Empty;
        //public decimal TotalQty { get; set; } = 0;
        //public string UserDef1 { get; set; } = string.Empty;
        //public string UserStamp { get; set; } = string.Empty;
        //public string Warehouse { get; set; } = string.Empty;
        //public bool LotControlled { get; set; } = false;


        public int InternalReceiptLineNum { get; set; } = 0;
        public bool CatchWeightReqd { get; set; } = false;
        public string Company { get; set; } = string.Empty;
        public decimal ConversionHeight { get; set; } = 0;
        public decimal ConversionLength { get; set; } = 0;
        public decimal ConversionQty { get; set; } = 0;
        public string? ConversionUm { get; set; }
        public decimal ConversionWeight { get; set; } = 0;
        public decimal ConversionWidth { get; set; } = 0;
        public string? CustomerOrderNum { get; set; }
        public DateTime DateTimeStamp { get; set; } = DateTime.Now;
        public int ErpOrderLineNum { get; set; } = 0;
        public string? ErpOrderNum { get; set; }
        public string? ErpOrderType { get; set; }
        public string? ExpectedInvSts { get; set; }
        public DateTime? ExpirationDateTime { get; set; }
        public string? HazardousCode { get; set; }
        public string? InterfaceRecordId { get; set; }
        public int InternalReceiptNum { get; set; } = 0;
        public string? InventorySts { get; set; }
        public string Item { get; set; } = string.Empty;
        public string ItemCategory1 { get; set; } = string.Empty;
        public string? ItemCategory2 { get; set; }
        public string? ItemCategory3 { get; set; }
        public string? ItemCategory4 { get; set; }
        public string? ItemCategory5 { get; set; }
        public string? ItemCategory6 { get; set; }
        public string? ItemCategory7 { get; set; }
        public string? ItemCategory8 { get; set; }
        public string? ItemCategory9 { get; set; }
        public string? ItemCategory10 { get; set; }
        public string? ItemClass { get; set; }
        public string? ItemColor { get; set; }
        public string? ItemDepartment { get; set; }
        public string ItemDesc { get; set; } = string.Empty;
        public string ItemDimensionUm { get; set; } = string.Empty;
        public string? ItemDivision { get; set; }
        public decimal ItemHeight { get; set; } = 0;
        public decimal ItemLength { get; set; } = 0;
        public decimal ItemListPrice { get; set; } = 0;
        public decimal ItemNetPrice { get; set; } = 0;
        public string? ItemSize { get; set; }
        public string? ItemStyle { get; set; }
        public decimal ItemWeight { get; set; } = 0;
        public decimal ItemWidth { get; set; } = 0;
        public int LaunchNum { get; set; } = 0;
        public string? LocatingRule { get; set; }
        public string? Lot { get; set; }
        public bool LotControlled { get; set; } = false;
        public bool? ManuallyEntered { get; set; }
        public DateTime? ManufacturedDateTime { get; set; }
        public decimal OpenQty { get; set; } = 0;
        public decimal OriginalTotalQuantity { get; set; } = 0;
        public int Priority { get; set; } = 0;
        public string ProcessStamp { get; set; } = string.Empty;
        public int PurchaseOrderDetailId { get; set; } = 0;
        public string PurchaseOrderId { get; set; } = string.Empty;
        public int PurchaseOrderLineNumber { get; set; } = 0;
        public int PutListNum { get; set; } = 0;
        public string? PutLoc { get; set; }
        public string? PutZone { get; set; }
        public string QuantityUm { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; } = DateTime.Now;
        public string ReceiptId { get; set; } = string.Empty;
        public bool? SerialNumReqd { get; set; }
        public string ShipFrom { get; set; } = string.Empty;
        public string? SourceId { get; set; }
        public string? StatusFlowName { get; set; }
        public decimal TotalQty { get; set; } = 0;
        public decimal? TotalWeight { get; set; }
        public string UserDef1 { get; set; } = string.Empty;
        public string? UserDef2 { get; set; }
        public string? UserDef3 { get; set; }
        public string? UserDef4 { get; set; }
        public string? UserDef5 { get; set; }
        public string? UserDef6 { get; set; }
        public int UserDef7 { get; set; } = 0;
        public int UserDef8 { get; set; } = 0;
        public string UserStamp { get; set; } = string.Empty;
        public decimal Value { get; set; } = 0;
        public string? VolumeUm { get; set; }
        public string Warehouse { get; set; } = string.Empty;
        public string? WeightUm { get; set; }






    }

    public class ContainerData
    {
        public int INTERNAL_REC_CONT_NUM { get; set; }
        public string CONTAINER_ID { get; set; }
        public string ITEM { get; set; }
        public int CONVERTED_LOC_QTY { get; set; }
        public string CONVERTED_QTY_UM { get; set; }
        public string TO_LOCATION { get; set; }
        public int PARENT { get; set; }
        public string CONTAINER_TYPE { get; set; }
        public int STATUS { get; set; }
        public string STATUS_FAILED { get; set; }
        public string UPLOAD_INTERFACE_BATCH { get; set; }
        public string LOCATING_RULE { get; set; }
        public string USED_BY_IMMED_NEED { get; set; }
        public string COMPANY { get; set; }
        public string FROM_LOCATION { get; set; }
        public string DIMENSION_UM { get; set; }
        public string DISPOSITION_CODE { get; set; }
        public string EXPIRATION_DATE_TIME { get; set; }
        public int HEIGHT { get; set; }
        public string INCOMING_PD_LOC { get; set; }
        public int INTERNAL_LOC_CONT_NUM { get; set; }
        public int INTERNAL_RECEIPT_LINE_NUM { get; set; }
        public string INVENTORY_STS { get; set; }
        public string ITEM_CLASS { get; set; }
        public int LENGTH { get; set; }
        public string LOT { get; set; }
        public string MANUFACTURED_DATE_TIME { get; set; }
        public string OUTGOING_PD_LOC { get; set; }
        public string QC_INSPECTION { get; set; }
        public string STATUS_FLOW_NAME { get; set; }
        public string TO_WAREHOUSE { get; set; }
        public int WEIGHT { get; set; }
        public string WEIGHT_UM { get; set; }
        public int WIDTH { get; set; }
        public int QUANTITY { get; set; }
        public string QUANTITY_UM { get; set; }
        public string CONTCOUNT { get; set; }
        public string INTERNAL_GROUP_NUM { get; set; }
        public string CLOSED { get; set; }
        public string ITEM_DESC { get; set; }
        public string IsWorkCreated { get; set; }
        public int ImmediateNeedsCount { get; set; }
        public string ImmediateNeedsQty { get; set; }
        public string ImmediateNeedsQtyUM { get; set; }
        public int CREATED_BY { get; set; }
        public bool isImmediateNeedsPresent { get; set; }
    }

    public class NewItemUnitOfMeasureDO
    {
        public int InternalItemUm { get; set; }
        public string Company { get; set; }
        public int ConversionQty { get; set; }
        public DateTime DateTimeStamp { get; set; }
        public string DimensionUm { get; set; }
        public int EpcPackageId { get; set; }
        public int Height { get; set; }
        public string Item { get; set; }
        public object ItemClass { get; set; }
        public int Length { get; set; }
        public object MovementCls { get; set; }
        public object ProcessStamp { get; set; }
        public string QuantityUm { get; set; }
        public int Sequence { get; set; }
        public object SlottingId { get; set; }
        public int SlottingPalletHi { get; set; }
        public int SlottingPalletTi { get; set; }
        public bool TreatAsLoose { get; set; }
        public int TreatFullPct { get; set; }
        public object UserDef1 { get; set; }
        public object UserDef2 { get; set; }
        public object UserDef3 { get; set; }
        public object UserDef4 { get; set; }
        public object UserDef5 { get; set; }
        public object UserDef6 { get; set; }
        public int UserDef7 { get; set; }
        public int UserDef8 { get; set; }
        public string UserStamp { get; set; }
        public int Weight { get; set; }
        public string WeightUm { get; set; }
        public int Width { get; set; }
    }

    public class RootNewItemUnitOfMeasure
    {
        public NewItemUnitOfMeasureDO NewItemUnitOfMeasureDO { get; set; }
        public bool Validated { get; set; }
        public bool LocUMWarningForExistingInventoryProcessed { get; set; }
        public bool LocUMWarningForExistingOverridesProcessed { get; set; }
        public bool UserChoiceOnLocUmWarningForExistingInventory { get; set; }
    }

    public class ReceiptHeader
    {
        public DateTime? ArrivedDateTime { get; set; }
        public string BolNumAlpha { get; set; }
        public string Carrier { get; set; }
        public string CarrierService { get; set; }
        public DateTime? CloseDate { get; set; }
        public string Company { get; set; }
        public DateTime? CreationDateTimeStamp { get; set; }
        public string CreationProcessStamp { get; set; }
        public DateTime? EndUnitizeDateTime { get; set; }
        public string ErpOrderNum { get; set; }
        public string ErpOrderType { get; set; }
        public string InPreCheckinCtrCreation { get; set; }
        public string InterfaceRecordId { get; set; }
        public string InternalReceiptNum { get; set; }
        public string LeadingSts { get; set; }
        public DateTime? LeadingStsDate { get; set; }
        public string LeadingStsFailed { get; set; }
        public string LicensePlateId { get; set; }
        public string ManuallyEntered { get; set; }
        public string PackingListId { get; set; }
        public string Priority { get; set; }
        public string ProNumAlpha { get; set; }
        public string QuantityUm { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public string ReceiptId { get; set; }
        public string ReceiptIdType { get; set; }
        public string ReceiptType { get; set; }
        public DateTime? ScheduledDateTime { get; set; }
        public string SealId { get; set; }
        public string ShipFrom { get; set; }
        public string ShipFromAddress1 { get; set; }
        public string ShipFromAddress2 { get; set; }
        public string ShipFromAddress3 { get; set; }
        public string ShipFromAttentionTo { get; set; }
        public string ShipFromCity { get; set; }
        public string ShipFromCountry { get; set; }
        public string ShipFromEmailAddress { get; set; }
        public string ShipFromFaxNum { get; set; }
        public string ShipFromName { get; set; }
        public string ShipFromPhoneNum { get; set; }
        public string ShipFromPostalCode { get; set; }
        public string ShipFromState { get; set; }
        public string SourceAddress1 { get; set; }
        public string SourceAddress2 { get; set; }
        public string SourceAddress3 { get; set; }
        public string SourceAttentionTo { get; set; }
        public string SourceCity { get; set; }
        public string SourceCountry { get; set; }
        public string SourceEmailAddress { get; set; }
        public string SourceFaxNum { get; set; }
        public string SourceId { get; set; }
        public string SourceName { get; set; }
        public string SourcePhoneNum { get; set; }
        public string SourcePostalCode { get; set; }
        public string SourceState { get; set; }
        public DateTime? StartUnitizeDateTime { get; set; }
        public string TotalContainers { get; set; }
        public string TotalLines { get; set; }
        public string TotalQty { get; set; }
        public string TotalValue { get; set; }
        public string TotalVolume { get; set; }
        public string TotalWeight { get; set; }
        public string TrailerId { get; set; }
        public string TrailerYardStatusId { get; set; }
        public string TrailingSts { get; set; }
        public DateTime? TrailingStsDate { get; set; }
        public string TrailingStsFailed { get; set; }
        public string UploadInterfaceBatch { get; set; }
        public string VolumeUm { get; set; }
        public string Warehouse { get; set; }
        public string WeightUm { get; set; }
        public string UserDef1 { get; set; }
        public string UserDef2 { get; set; }
        public string UserDef3 { get; set; }
        public string UserDef4 { get; set; }
        public string UserDef5 { get; set; }
        public string UserDef6 { get; set; }
        public string UserDef7 { get; set; }
        public string UserDef8 { get; set; }
        public string UserStamp { get; set; }
        public string ProcessStamp { get; set; }
        public DateTime? DateTimeStamp { get; set; }
    }

    public class DeleteReceipt
    {
        public string InternalReceiptNum { get; set; }
    }



}

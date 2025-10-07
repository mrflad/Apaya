namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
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
}

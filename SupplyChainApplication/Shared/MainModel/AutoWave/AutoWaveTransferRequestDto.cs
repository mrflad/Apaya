namespace SupplyChainApplication.Shared.MainModel.AutoWave
{
    public class AutoWaveTransferRequestDto
    {
        public string TransferRequestNo { get; set; } = string.Empty;
        public string InternalShipNum { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }
        public TimeSpan OrderTime { get; set; }

        public DateTime ExpiredDate { get; set; }
        public DateTime RequestedShipDate { get; set; }

        public string TrType { get; set; } = string.Empty;

        public string FromSiteId { get; set; } = string.Empty;
        public string FromSiteName { get; set; } = string.Empty;

        public string ToSiteId { get; set; } = string.Empty;
        public string ShipToName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;
        public string SubCategoryName { get; set; } = string.Empty;

        public string FunctionName { get; set; } = string.Empty;
        public string SubFunctionName { get; set; } = string.Empty;

        public string MasterBrandName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;

        public string ItemNo { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string? LotTable2 { get; set; }

        public string Status1 { get; set; } = string.Empty;
        public string LeadingStatus { get; set; } = string.Empty;
        public string TrailingStatus { get; set; } = string.Empty;

        public string? RejectionNote { get; set; }

        public decimal QuantityBase { get; set; }
        public decimal OutstandingQuantityBase { get; set; }

        public string? Comment { get; set; }
        public string Uom { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;
        public string PhoneNum { get; set; } = string.Empty;

        public decimal Weight { get; set; }
        public decimal Volume { get; set; }

        public string? CustomerPo { get; set; }

        public string InternalShipmentLineNum { get; set; } = string.Empty;
        public string WaveNum { get; set; } = string.Empty;

        public int StockWms { get; set; }

        public string KategoriKota { get; set; } = string.Empty;
        public string NettGross { get; set; } = string.Empty;

        public string ItemClassByLocation { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
    }
}

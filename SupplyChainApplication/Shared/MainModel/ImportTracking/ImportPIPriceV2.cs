using System;
using System.Collections.Generic;

namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIPriceRequest
    {
        public string ItemNo { get; set; } = string.Empty;
        public string VendorNo { get; set; } = string.Empty;
        public string StoreGroup { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public string PurhaseUOM { get; set; } = string.Empty;
        public string SalesUOM { get; set; } = string.Empty;
        public string FphNo { get; set; } = string.Empty;
        public int Currency { get; set; } = 0;
    }

    public class ImportPIPriceRespond
    {
        public List<Data> Data { get; set; } = new List<Data>();
        public ErrorResult ErrorResult { get; set; } = new ErrorResult();
    }

    public class Data
    {
        public string ItemNo { get; set; } = string.Empty;
        public string VendorNo { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;
        public DateTime StartingDate { get; set; }
        public decimal DirectUnitCost { get; set; }
        public int MinQty { get; set; } = 0;
        public DateTime EndingDate { get; set; }
        public string Uom { get; set; } = string.Empty;
        public string VariantCode { get; set; } = string.Empty;
        public int Type { get; set; } = 0;
        public string VendorName { get; set; } = string.Empty;
        public string ItemDesc { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string FphNo { get; set; } = string.Empty;
        public string StoreNo { get; set; } = string.Empty;
        public int Currency { get; set; }
    }

    public class ErrorResult
    {
        public string ErrorCode { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }

}

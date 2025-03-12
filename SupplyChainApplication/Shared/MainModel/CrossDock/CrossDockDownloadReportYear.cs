using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class reqCrossDockDownloadReportYear
    {
        public string IdCode { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
    }
    public class respCrossDockDownloadReportYear
    {
        public string IdCode { get; set; } = string.Empty;
        public string VendorName { get; set; }
        public string FromSiteName { get; set; }
        public string ToSiteName { get; set; }
        public string NoLmVendor { get; set; }
        public string TotalKoli { get; set; }
        public string TotalDocument { get; set; } = string.Empty;
        public string CreateDate { get; set; }
        public string FromSiteNameTransit { get; set; } = string.Empty;
        public string ToSiteNameTransit { get; set; }
        public string NoLm { get; set; }
        public string Status { get; set; }
        public string ProcessSent { get; set; }
        public string EndStatus { get; set; }
        public string NoTr { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string Qty { get; set; }
        public string CostAmount { get; set; }
        public string AmountSupplier { get; set; } = "0";
    }
}

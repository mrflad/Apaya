using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.FlowThru
{
    public class ModelFlowThruDownloadAll
    {
        public string DocumentNo { get; set; } = string.Empty;
        public string VendorNo { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public DateTime RepsysDate { get; set; }    
        public string POStatus { get; set; } = string.Empty;
        public string POItem { get; set; } = string.Empty;
        public decimal POQuantity { get; set; } = 0;

        public string FromSiteId_Store { get; set; } = string.Empty;
        public string FromSiteName_Store { get; set; } = string.Empty;
        public string ToSiteId_Store { get; set; } = string.Empty;
        public string ToSiteName_Store { get; set; } = string.Empty;
        public string StoreStatus { get; set; } = string.Empty;
        public string StoreItem { get; set; } = string.Empty;
        public decimal StoreQuantity { get; set; } = 0;

        public string TRDocumentNo_Store { get; set; } = string.Empty;
        public string TRNoNav_Store { get; set; } = string.Empty;
        public string TRStatus_Store { get; set; } = string.Empty;
        public string TRItem_Store { get; set; } = string.Empty;
        public decimal TRQuantity_Store { get; set; } = 0;

        public string FromSiteId_DC { get; set; } = string.Empty;
        public string FromSiteName_DC { get; set; } = string.Empty;
        public string ToSiteId_DC { get; set; } = string.Empty;
        public string ToSiteName_DC { get; set; } = string.Empty;
        public string DCStatus { get; set; } = string.Empty;
        public string DCItem { get; set; } = string.Empty;
        public decimal DCQuantity { get; set; } = 0;

        public string TRDocumentNo_DC { get; set; } = string.Empty;
        public string TRNoNav_DC { get; set; } = string.Empty;
        public string TRStatus_DC { get; set; } = string.Empty;
        public string TRItem_DC { get; set; } = string.Empty;
        public decimal TRQuantity_DC { get; set; } = 0;
    }
}

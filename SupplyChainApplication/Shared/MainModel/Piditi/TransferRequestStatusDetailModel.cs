using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class TransferRequestStatusDetailModel
    {

        public string OriginalTRNo { get; set; }
        public string TransferFromCode { get; set; }
        public string TransferFromName { get; set; }
        public string TransferToCode { get; set; }
        public string TransferToName { get; set; }
        public string TransferToAddress { get; set; }
        public string TransferToAddress2 { get; set; }
        public string TransferToContact { get; set; }
        public string Createdby { get; set; }
        public string MasterBrandName { get; set; }
        public string BrandName { get; set; }
        public string ItemCategory { get; set; }
        public string Expired { get; set; }
        public string Status { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string TransferToNPNo { get; set; }
        public string TransferToReceiptNo { get; set; }
        public string SentRequestDate { get; set; }
        public string SentRequestTime { get; set; }
        public string RequestDeliveryDate { get; set; }
        public string TRQuantity { get; set; }
        public string TONo { get; set; }
        public string TOPostingDate { get; set; }
        public string ShippingTime { get; set; }
        public string TOQuantity { get; set; }
        public string TINo { get; set; }
        public string TIPostingDate { get; set; }
        public string ReceivingTime { get; set; }
        public string TIQuantity { get; set; }
        public string OutstandingTOQty { get; set; }
        public string TRComment { get; set; }
        public string GenerateBy { get; set; }
        public string CustStore { get; set; }
        public string LocalImport { get; set; }
        public string DepartureDate { get; set; }
        public string RFQNo { get; set; }
        public string ConfirmedICBy { get; set; }
        public string ItemABCDClass { get; set; }
        public string Assortment { get; set; }
        public string UMURTR { get; set; }
        public string TOSTOREDAY { get; set; }
        public string ServiceDAY { get; set; }
        public string REGION { get; set; }
        public string ExternalDocumentNo { get; set; }

        public bool IsValid { get; set; }



    }
}

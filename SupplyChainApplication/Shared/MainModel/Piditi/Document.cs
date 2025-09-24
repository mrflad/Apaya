using System;
using System.Collections.Generic;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class Document
    {
        public Guid Id { get; set; }
        public string DocumentNo { get; set; } = string.Empty;
        public string Store { get; set; } = string.Empty;
        public int SourceId { get; set; } = 0;
        public string SourceofSupplied { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public string ReplenishmentNo { get; set; } = string.Empty;
        public string ReceiptNo { get; set; } = string.Empty;
        public string NotaPenjualanNo { get; set; } = string.Empty;
        public string RfqNo { get; set; } = string.Empty;
        public string AssortmentNo { get; set; } = string.Empty;
        public string ExternalDocumentNo { get; set; } = string.Empty;
        public bool IsXDock { get; set; } = false;
        public int SourceofSuppliedType { get; set; } = 0;
        public List<SourceLine> SourceLines { get; set; }
        public string VendorShipmentNo { get; set; } = string.Empty;
        public string VendorInvoiceNo { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public class SourceLine
    {
        public int LineType { get; set; } = 0;
        public string ItemNo { get; set; } = string.Empty;
        public int Quantity { get; set; } = 0;
        public string UnitofMeasureCode { get; set; } = string.Empty;
        public bool ItemBonus { get; set; } = false;
        public string LotNo { get; set; } = string.Empty;
        public string ShipmentId { get; set; } = string.Empty;
        public string username { get; set; } = string.Empty;
        public string BaSistem { get; set; } = string.Empty;
        public string storenya { get; set; } = string.Empty;
        public string Asalnya { get; set; } = string.Empty;

        public string Commentnya { get; set; } = string.Empty;
        public string Initial { get; set; } = string.Empty;

        public string UOM { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string TotalQty { get; set; } = string.Empty;
        public string OriginalTRNo { get; set; } = string.Empty;
        public string BANew { get; set; } = string.Empty;
    }
}

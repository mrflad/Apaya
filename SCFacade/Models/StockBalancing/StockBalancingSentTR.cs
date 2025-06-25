using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCFacade.Models.StockBalancing
{
    public class RootObject
    {
        public string Id { get; set; }
        public string DocumentNo { get; set; }
        public string Store { get; set; }
        public int SourceId { get; set; }
        public string SourceofSupplied { get; set; }
        public string CategoryCode { get; set; }
        public string ExternalDocumentNo { get; set; }
        public int SourceofSuppliedType { get; set; }
        public string StatusInterfaceId { get; set; }
        public bool isXDock { get; set; }
        public string AssortmentNo { get; set; }
        public string vendorShipmentNo { get; set; }
        public string vendorInvoiceNo { get; set; }
        public string Notes { get; set; }
        public List<SourceLine> SourceLines { get; set; }
    }

    public class SourceLine
    {
        public int LineType { get; set; }
        public string Id { get; set; }
        public int LineNo { get; set; }
        public string ItemNo { get; set; }
        public decimal Quantity { get; set; }
        public string UnitofMeasureCode { get; set; }
        public bool ItemBonus { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public string LotNo { get; set; }
        public int NPLineNo { get; set; }
        public string NPNo { get; set; }
        public string Description { get; set; }
        public bool ExcludePrint { get; set; }
    }

    }


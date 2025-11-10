using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.BIStockSales
{
    public class BIStockSalesModel
    {
        public string SalesCategory { get; set; }
        public string Consignment { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public string CategoryDescription { get; set; }   
        public string ItemMasterBrand { get; set; }    
        public string ItemFunction { get; set; }          
        public string ItemSubFunction { get; set; }
        public string ItemCode { get; set; }     
        public string ItemName { get; set; }
        public string TransactionCost { get; set; }   
        public string QtyBaseUOM { get; set; }   
        public string StockValue { get; set; }   
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Planogram
{
    public class PlanogramModel
    {
        public string PlanogramId { get; set; } 
        public string StoreId { get; set; }         //
        public string StoreName { get; set; }       //
        public string CategoryId { get; set; }      //
        public string CategoryName { get; set; }    //
        public string ItemNo { get; set; }          //
        public string Barcode { get; set; }         
        public string Description { get; set; }     //
        public string FileSource { get; set; }
        public string PlanogramItem { get; set; }   //
        public string Capacity { get; set; }   //
    }
}

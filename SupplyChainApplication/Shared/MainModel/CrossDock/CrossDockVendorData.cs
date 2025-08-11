using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockVendorData
    {
       
        public List<CrossDockVendor> CrossDockVendorDetail { get; set; } = new List<CrossDockVendor>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }


  

}

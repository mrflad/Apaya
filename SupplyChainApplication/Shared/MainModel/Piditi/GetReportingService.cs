using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetReportingService
    {
        public Int32 FromSideId { get; set; } = 0;
        public string ToSideID { get; set; }
        public string NoBA { get; set; }
    

        public string Category { get; set; }
        public string Date {  get; set; }
      

    }
}

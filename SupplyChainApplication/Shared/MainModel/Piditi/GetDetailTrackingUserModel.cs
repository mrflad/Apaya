using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetDetailTrackingUserModel
    {

        public string itemNo { get; set; }
        public string lotNo { get; set; }
        public string sourceofSupplied { get; set; }
        public string store { get; set; }
        public int quantity { get; set; }
        public string NoBA { get; set; }
        public string StatusSend { get; set; }

    }
}

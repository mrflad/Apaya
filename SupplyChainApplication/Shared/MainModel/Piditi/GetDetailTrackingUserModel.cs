using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetDetailTrackingUserModel
    {
        public string IdDetailTrackingUser { get; set; }
        public string itemNo { get; set; }
        public string lotNo { get; set; }
        public string sourceofSupplied { get; set; }
        public string store { get; set; }
        public string Uom { get; set; }
        public int quantity { get; set; }
        public string NoBA { get; set; }
        public string OriginalTRNo { get; set; }
        public string StatusSend { get; set; }
        public DateTime AuditDateTime { get; set; }

    }
}

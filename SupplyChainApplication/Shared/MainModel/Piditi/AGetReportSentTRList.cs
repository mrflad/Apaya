using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class AGetReportSentTRList
    {

        public string ItemNo { get; set; }
        public string LotNo { get; set; }
        public string JsonIsiData { get; set; }
        public string StatusSend { get; set; }
        public string AuditDateTime { get; set; }
        public string Qty { get; set; }
    }
}

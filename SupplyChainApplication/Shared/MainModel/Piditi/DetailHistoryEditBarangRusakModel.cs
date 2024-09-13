using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class DetailHistoryEditBarangRusakModel
    {

        public string itemno { get; set; }
        public string qty { get; set; }
        public string qtylama { get; set; }
        public string lottable { get; set; }
        public string reason { get; set; }
        public string NomorBA { get; set; }
        public string Initial { get; set; }
        public string AuditUsername { get; set; }
        public DateTime? AuditDateTime { get; set; }

    }
}

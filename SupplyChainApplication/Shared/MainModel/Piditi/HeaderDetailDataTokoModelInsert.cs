using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class HeaderDetailDataTokoModelInsert
    {
        public InsertHeaderDataToko HeaderToko { get; set; }
        public List<InsertDetailDataTokoItem> DetailDataToko { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class HeaderDetaiTrackingUserInsert
    {
        public AInsertHeaderTrackingUser HeaderTrackingUserInsert { get; set; }
        public List<AInsertDetailTrackingUser> DetailTrackingUserInsert { get; set; }

    }
}

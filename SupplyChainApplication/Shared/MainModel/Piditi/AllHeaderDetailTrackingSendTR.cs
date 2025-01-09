using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class AllHeaderDetailTrackingSendTR
    {
        public AHeaderTrackingSendTRStatusTypeModel HeaderTrackingSend { get; set; }
        public List<ADetailTrackingSendTRStatusTypeModelInsert> DetailTrackingSend { get; set; }
        public List<AInsertDetailTrackingUser> DetailTrackingUserInsert { get; set; }
       
    }
}

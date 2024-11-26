using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class CheckHeaderDetailDataDCModel
    {
        public CekDataDCChecker HeaderCheck { get; set; }
        public List<DetailDataDC> DetailsCheck { get; set; }
    }
}

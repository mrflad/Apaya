using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class ParameterSelesaiMuat
    {

        public DailyDeliveryModelQuerySelesaiMuat SentDataSelesaiMuatReportService { get; set; } = new DailyDeliveryModelQuerySelesaiMuat();
        
        public List<SentNoKoliV2> TransportTrackingNoKoliV2Parameter { get; set; } = new List<SentNoKoliV2>();


    }
}

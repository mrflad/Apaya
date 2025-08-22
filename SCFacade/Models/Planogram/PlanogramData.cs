using SCFacade.Models.Planogram;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCFacade.Models.Planogram
{
    public class PlanogramData
    {
        public List<PlanogramModel> PlanogramDetail { get; set; } = new List<PlanogramModel>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
        public string CategoryId { get; set; } = string.Empty;

    }
}

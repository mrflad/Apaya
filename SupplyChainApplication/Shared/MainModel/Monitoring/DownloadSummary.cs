using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Monitoring
{
    public class ReqDS
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
    }

    public class RespDS
    {
        public string IdCode { get; set; }
        public int Id { get; set; }
        public int IdHeader { get; set; }
        public int SiteCode { get; set; }
        public string SiteName { get; set; }
        public string Category { get; set; }
        public string MasterBrand { get; set; }
        public string ItemCode { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal Value { get; set; }
        public string Groups { get; set; }
        public string RemarkFromIC { get; set; }
        public string Feedback { get; set; }
        public string FeedbackIC { get; set; }
        public int IdStatus { get; set; }
        public string Reason { get; set; }
        public int EditStatus { get; set; }
        public string Remark { get; set; }
        public string Editor { get; set; }
        public DateTime EditTime { get; set; }
    }
}

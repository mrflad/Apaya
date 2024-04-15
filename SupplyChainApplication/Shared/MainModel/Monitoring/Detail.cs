using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Monitoring
{
    public class Detail
    {
        public int Id { get; set; } = 0;
        public int IdHeaderMonitoring { get; set; } = 0;
        public int SiteCode { get; set; } = 0;
        public string SiteName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string MasterBrand { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Quantity { get; set; } = 0;
        public decimal Value { get; set; } = 0;
        public string Groups { get; set; } = string.Empty;
        public string RemarkFromIC { get; set; } = string.Empty;
        public string Feedback { get; set; } = string.Empty;
        public string FeedbackIC { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string Reason { get; set; } = string.Empty;
    }
}

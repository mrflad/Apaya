using System.Data;

namespace SCFacade.Models.Piditi
{
    public class HeaderDetailPicklistModel
    {
        public GetNewHeaderPicklist Header { get; set; }
        public List<DetailPicklist> Details { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCFacade.Models.StockBalancing
{
    public class Root
    {
        public Data Data { get; set; }
        public ErrorResult ErrorResult { get; set; }
    }

    public class Data
    {
        public PO PO { get; set; }
        public TR TR { get; set; }
    }

    public class PO
    {
        public List<POData> Data { get; set; }
        public ErrorResult ErrorResult { get; set; }
    }

    public class POData
    {
        public string Data { get; set; }
        public ErrorResult ErrorResult { get; set; }
    }

    public class TR
    {
        public List<object> Data { get; set; }
        public ErrorResult ErrorResult { get; set; }
    }

    public class ErrorResult
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }



}

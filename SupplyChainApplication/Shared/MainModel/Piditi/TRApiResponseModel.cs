using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class TRApiResponseModel<T>
    {



        public class Data
        {
            public PO PO { get; set; }
            public TR TR { get; set; }
        }

        public class ErrorResult
        {
            public string errorCode { get; set; }
            public string errorMessage { get; set; }
        }

        public class PO
        {
            public List<object> data { get; set; }
            public ErrorResult errorResult { get; set; }
        }

        public class Root
        {
            public Data data { get; set; }
            public ErrorResult errorResult { get; set; }
        }

        public class TR
        {
            public List<object> data { get; set; }
            public ErrorResult errorResult { get; set; }
        }
    }

}
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ReportDC;
using System.Net.Http.Json;
using SupplyChainApplication.Shared.DbModel;
using DocumentFormat.OpenXml.Wordprocessing;
using Irony.Parsing;
using Newtonsoft.Json.Linq;

namespace SupplyChainApplication.Client.Services.ReportDC
{
    public class ReportDCServices : IReportDCServices
    {
        private readonly HttpClient _http;
        public ReportDCServices(HttpClient http)
        {
            _http = http;
        }

        public async Task<ResultModel<List<ReportDOValue>>> GetDataDOWithValue(string token, QueryModel<ReportDOValue> data)
        {
            ResultModel<List<ReportDOValue>> res = new ResultModel<List<ReportDOValue>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReportDOValue>>($"api/ReportDC/GetDataDOWithValue", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReportDOValue>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

    }
}

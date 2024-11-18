using Irony.Parsing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ReportDC;
using SupplyChainApplication.Shared.MainModel.Stream;
using static System.Net.WebRequestMethods;

namespace SupplyChainApplication.Server.Controllers
{
    [Route("api/ReportDC")]
    [ApiController]
    public class ReportDCController : Controller
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;

        public ReportDCController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _configuration = config;
            _http.BaseAddress = new Uri(_configuration.GetValue<string>("ConnectionStrings:SCFacade"));
        }

        [HttpPost("GetDataDOWithValue")]
        public async Task<IActionResult> GetDataDOWithValue([FromHeader(Name = "Authorization")] string token, QueryModel<ReportDOValue> data)
        {
            ResultModel<List<ReportDOValue>> res = new ResultModel<List<ReportDOValue>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReportDOValue>>($"api/ReportDCFacade/GetDataDOWithValue", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReportDOValue>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


    }
}

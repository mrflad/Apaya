using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.StockBalancing;
using System.Net;



namespace SCFacade.Controllers
{
    [Route("api/StockBalancingFacade")]
    [Authorize]
    [ApiController]
    public class StockBalancingController : Controller
    {
        private readonly HttpClient _http;
        string Audience;
        string Issuer;
        string IssuerSigningKey;


        public StockBalancingController(HttpClient http, IConfiguration config)
        {
            var handler = new HttpClientHandler
            {
                UseDefaultCredentials = true,
                Credentials = new NetworkCredential(config.GetValue<string>("Auth:UserReportService"), config.GetValue<string>("Auth:PassReportService"))

            };

            _http = new HttpClient(handler) { BaseAddress = new Uri(config.GetValue<string>("BaseUri:SCBR")) };
            Audience = config.GetValue<string>("Auth:Audience");
            Issuer = config.GetValue<string>("Auth:Issuer");
            IssuerSigningKey = config.GetValue<string>("Auth:IssuerSigningKey");
        }

        [HttpPost("StockBalancingGetUIHeader")]
        public async Task<IActionResult> StockBalancingGetUIHeader(QueryModel<StockBalancingHeader> data)
        {
            ResultModel<List<StockBalancingHeader>> res = new ResultModel<List<StockBalancingHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingHeader>>($"api/StockBalancingBR/StockBalancingGetUIHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<StockBalancingHeader>>>();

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

        [HttpPost("StockBalancingGetUIHeaderTotalRow")]
        public async Task<IActionResult> StockBalancingGetUIHeaderTotalRow(QueryModel<StockBalancingHeader> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingHeader>>($"api/StockBalancingBR/StockBalancingGetUIHeaderTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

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

        [HttpPost("StockBalancingGetUIMasterItem")]
        public async Task<IActionResult> StockBalancingGetUIMasterItem(QueryModel<StockBalancingMasterItem> data)
        {
            ResultModel<List<StockBalancingMasterItem>> res = new ResultModel<List<StockBalancingMasterItem>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingMasterItem>>($"api/StockBalancingBR/StockBalancingGetUIMasterItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<StockBalancingMasterItem>>>();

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

        [HttpPost("StockBalancingGetUIMasterItemTotalRow")]
        public async Task<IActionResult> StockBalancingGetUIMasterItemTotalRow(QueryModel<StockBalancingMasterItem> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingMasterItem>>($"api/StockBalancingBR/StockBalancingGetUIMasterItemTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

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

        [HttpPost("StockBalancingGetUIHeaderById")]
        public async Task<IActionResult> StockBalancingGetUIHeaderById(QueryModel<StockBalancingHeader> data)
        {
            ResultModel<StockBalancingHeader> res = new ResultModel<StockBalancingHeader>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingHeader>>($"api/StockBalancingBR/StockBalancingGetUIHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<StockBalancingHeader>>();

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

        [HttpPost("StockBalancingGetUIDetailByHeaderId")]
        public async Task<IActionResult> StockBalancingGetUIDetailByHeaderId(QueryModel<StockBalancingDetail> data)
        {
            ResultModel<List<StockBalancingDetail>> res = new ResultModel<List<StockBalancingDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingDetail>>($"api/StockBalancingBR/StockBalancingGetUIDetailByHeaderId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<StockBalancingDetail>>>();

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

        [HttpPost("StockBalancingGetUIDownload")]
        public async Task<IActionResult> StockBalancingGetUIDownload(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/StockBalancingBR/StockBalancingGetUIDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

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

        [HttpPost("StockBalancingGetUIDownloadMasterItem")]
        public async Task<IActionResult> StockBalancingGetUIDownloadMasterItem(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/StockBalancingBR/StockBalancingGetUIDownloadMasterItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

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

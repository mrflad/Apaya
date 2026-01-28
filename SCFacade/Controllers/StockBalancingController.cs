using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.StockBalancing;
using SCFacade.Services;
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

        StockBalancingService StockBalancingService = new StockBalancingService();

        string User = string.Empty;
        string Password = string.Empty;
        string AppId = string.Empty;
        string Url = string.Empty;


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

            User = config.GetValue<string>("ImportTrackingAuth:userName");
            Password = config.GetValue<string>("ImportTrackingAuth:password");
            AppId = config.GetValue<string>("ImportTrackingAuth:fromApplicationId");
            Url = config.GetValue<string>("ConnectionStrings:ImportAPI");


        }


        #region V1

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

        [HttpPost("StockBalancingGetRepsysTotalRowDate")]
        public async Task<IActionResult> StockBalancingGetRepsysTotalRowDate(QueryModel<StockBalancingHeader> data)
        {
            ResultModel<StockBalancingHeader> res = new ResultModel<StockBalancingHeader>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingHeader>>($"api/StockBalancingBR/StockBalancingGetRepsysTotalRowDate", data);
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

        #endregion

        #region V2

        #region Insert

        [HttpPost("StockBalancingV2InsertData")]
        public async Task<IActionResult> StockBalancingV2InsertData(QueryModel<StockBalancingV2Param> data)
        {
            ResultModel<QueryModel<StockBalancingV2Param>> res = new ResultModel<QueryModel<StockBalancingV2Param>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingV2Param>>($"api/StockBalancingBR/StockBalancingV2InsertData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<StockBalancingV2Param>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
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


        #endregion

        #region Get

        [HttpPost("StockBalancingV2GetHeader")]
        public async Task<IActionResult> StockBalancingV2GetHeader(QueryModel<StockBalancingV2Header> data)
        {
            ResultModel<List<StockBalancingV2Header>> res = new ResultModel<List<StockBalancingV2Header>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingV2Header>>($"api/StockBalancingBR/StockBalancingV2GetHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<StockBalancingV2Header>>>();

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

        [HttpPost("StockBalancingV2GetHeaderTotalRow")]
        public async Task<IActionResult> StockBalancingV2GetHeaderTotalRow(QueryModel<StockBalancingV2Header> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingV2Header>>($"api/StockBalancingBR/StockBalancingV2GetHeaderTotalRow", data);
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

        [HttpPost("StockBalancingV2GetHeaderStoreData")]
        public async Task<IActionResult> StockBalancingV2GetHeaderStoreData(QueryModel<StockBalancingV2HeaderStore> data)
        {
            ResultModel<StockBalancingV2HeaderStoreData> res = new ResultModel<StockBalancingV2HeaderStoreData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingV2HeaderStore>>($"api/StockBalancingBR/StockBalancingV2GetHeaderStoreData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<StockBalancingV2HeaderStoreData>>();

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

        [HttpPost("StockBalancingGetUIDateRepsys")]
        public async Task<IActionResult> StockBalancingGetUIDateRepsys(QueryModel<string> data)
        {
            ResultModel<StockBalancingV2Header> res = new ResultModel<StockBalancingV2Header>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/StockBalancingBR/StockBalancingGetUIDateRepsys", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<StockBalancingV2Header>>();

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

        [HttpPost("StockBalancingGetUIOrderDayRepsys")]
        public async Task<IActionResult> StockBalancingGetUIOrderDayRepsys(QueryModel<string> data)
        {
            ResultModel<List<StockBalancingV2Param>> res = new();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/StockBalancingBR/StockBalancingGetUIOrderDayRepsys", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<StockBalancingV2Param>>>();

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

        [HttpPost("StockBalancingGetUISiteRepsys")]
        public async Task<IActionResult> StockBalancingGetUISiteRepsys(QueryModel<string> data)
        {
            ResultModel<List<StockBalancingV2HeaderStore>> res = new();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/StockBalancingBR/StockBalancingGetUISiteRepsys", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<StockBalancingV2HeaderStore>>>();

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

        [HttpPost("StockBalancingV2GetHeaderById")]
        public async Task<IActionResult> StockBalancingV2GetHeaderById(QueryModel<StockBalancingV2Header> data)
        {
            ResultModel<StockBalancingV2Header> res = new ResultModel<StockBalancingV2Header>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingV2Header>>($"api/StockBalancingBR/StockBalancingV2GetHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<StockBalancingV2Header>>();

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

        [HttpPost("StockBalancingV2GetHeaderStoreStatus")]
        public async Task<IActionResult> StockBalancingV2GetHeaderStoreStatus(QueryModel<List<StockBalancingV2HeaderStore>> data)
        {
            ResultModel<List<StockBalancingV2HeaderStore>> res = new ResultModel<List<StockBalancingV2HeaderStore>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<List<StockBalancingV2HeaderStore>>>($"api/StockBalancingBR/StockBalancingV2GetHeaderStoreStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<StockBalancingV2HeaderStore>>>();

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

        [HttpPost("StockBalancingGetV2DownloadData")]
        public async Task<IActionResult> StockBalancingGetV2DownloadData(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/StockBalancingBR/StockBalancingGetV2DownloadData", data);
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

        [HttpPost("StockBalancingGetV2TRTracking")]
        public async Task<IActionResult> StockBalancingGetV2TRTracking(QueryModel<StockBalancingTRTracking> data)
        {
            ResultModel<List<StockBalancingTRTracking>> res = new ResultModel<List<StockBalancingTRTracking>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<StockBalancingTRTracking>>($"api/StockBalancingBR/StockBalancingGetV2TRTracking", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<StockBalancingTRTracking>>>();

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

        [HttpPost("StockBalancingTemplateItem")]
        public async Task<IActionResult> StockBalancingTemplateItem(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/StockBalancingBR/StockBalancingTemplateItem", data);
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

        [HttpPost("StockBalancingTemplateSite")]
        public async Task<IActionResult> StockBalancingTemplateSite(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/StockBalancingBR/StockBalancingTemplateSite", data);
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

        #endregion

        #region Update

        [HttpPost("StockBalancingV2UpdateHeaderStoreStatus")]
        public async Task<IActionResult> StockBalancingV2UpdateHeaderStoreStatus(QueryModel<List<StockBalancingV2HeaderStore>> data)
        {
            ResultModel<List<StockBalancingV2HeaderStore>> res = new ResultModel<List<StockBalancingV2HeaderStore>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<List<StockBalancingV2HeaderStore>>>($"api/StockBalancingBR/StockBalancingV2UpdateHeaderStoreStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<StockBalancingV2HeaderStore>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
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


        #endregion

        #region SentDataToBridgeNAV

        [HttpPost("StockBalancingSentBridgeTR")]
        public async Task<IActionResult> StockBalancingSentBridgeTR(QueryModel<StockBalancingV2HeaderStoreData> data)
        {
            ResultModel<StockBalancingV2HeaderStoreData> res = new ResultModel<StockBalancingV2HeaderStoreData>();
            IActionResult actionResult = null;

            try
            {
                List<StockBalancingTRTracking> track = new();
                string Token = await StockBalancingService.GetToken(Convert.ToInt32(AppId), Url, User, Password);

                if (Token != string.Empty)
                {
                    foreach (var tmpVal in data.Data.StockBalancingV2HeaderStore)
                    {
                        var GetDetailTR = data.Data.StockBalancingV2HeaderStoreDetail.Where(x => x.HeaderStoreId == tmpVal.HeaderStoreId).ToList();
                        var Result = await StockBalancingService.SentBridgeTR(tmpVal, GetDetailTR, data.Data.StockBalancingV2Header, Url,Token);
                        track.Add(Result);
                    }
                }

                if (track.Count() != 0)
                {
                    QueryModel<List<StockBalancingTRTracking>> tmpData = new();
                    tmpData.Data = new List<StockBalancingTRTracking>();
                    tmpData.Data = track;
                    await _http.PostAsJsonAsync<QueryModel<List<StockBalancingTRTracking>>>($"api/StockBalancingBR/StockBalancingV2InsertTRTracking", tmpData);
                }

                res.Data = data.Data;
                res.isSuccess = true;
                res.ErrorCode = "0";
                res.ErrorMessage = string.Empty;

                actionResult = Ok(res);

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

        #endregion


        #endregion

    }
}

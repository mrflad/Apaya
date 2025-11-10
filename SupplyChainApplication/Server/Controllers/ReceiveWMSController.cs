using Irony.Parsing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ReceiveWMS;
using SupplyChainApplication.Shared.MainModel.Stream;
using static System.Net.WebRequestMethods;

namespace SupplyChainApplication.Server.Controllers
{
    [Route("api/ReceiveWMS")]
    [ApiController]
    public class ReceiveWMSController : Controller
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;

        public ReceiveWMSController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _configuration = config;
            _http.BaseAddress = new Uri(_configuration.GetValue<string>("ConnectionStrings:SCFacade"));
        }


        #region Get

        [HttpPost("GetReceiveWMSHeaderStatus")]
        public async Task<IActionResult> GetReceiveWMSHeaderStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSHeader>> res = new ResultModel<List<ReceiveWMSHeader>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSFacade/GetReceiveWMSHeaderStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSHeader>>>();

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

        [HttpPost("GetReceiveWMSHeaderPage")]
        public async Task<IActionResult> GetReceiveWMSHeaderPage([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSHeader>> res = new ResultModel<List<ReceiveWMSHeader>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSFacade/GetReceiveWMSHeaderPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSHeader>>>();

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

        [HttpPost("GetReceiveWMSHeaderPageTotal")]
        public async Task<IActionResult> GetReceiveWMSHeaderPageTotal([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSFacade/GetReceiveWMSHeaderPageTotal", data);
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

        [HttpPost("GetReceiveWMSSCALETrailerIdPage")]
        public async Task<IActionResult> GetReceiveWMSSCALETrailerIdPage([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<List<ReceiveWMSTrailer>> res = new ResultModel<List<ReceiveWMSTrailer>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSFacade/GetReceiveWMSSCALETrailerIdPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSTrailer>>>();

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

        [HttpPost("GetReceiveWMSSCALETrailerIdPageTotal")]
        public async Task<IActionResult> GetReceiveWMSSCALETrailerIdPageTotal([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSFacade/GetReceiveWMSSCALETrailerIdPageTotal", data);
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

        [HttpPost("GetReceiveWMSHeader")]
        public async Task<IActionResult> GetReceiveWMSHeader([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<ReceiveWMSHeader> res = new ResultModel<ReceiveWMSHeader>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSFacade/GetReceiveWMSHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeader>>();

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

        [HttpPost("GetReceiveWMSChecker")]
        public async Task<IActionResult> GetReceiveWMSChecker([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSFacade/GetReceiveWMSChecker", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        [HttpPost("GetReceiveWMSDetail")]
        public async Task<IActionResult> GetReceiveWMSDetail([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSDetail>> res = new ResultModel<List<ReceiveWMSDetail>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSFacade/GetReceiveWMSDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSDetail>>>();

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

        [HttpPost("GetReceiveWMSStatus")]
        public async Task<IActionResult> GetReceiveWMSStatus([FromHeader(Name = "Authorization")] string token, QueryModel<string> data)
        {
            ResultModel<List<ReceiveWMSStatus>> res = new ResultModel<List<ReceiveWMSStatus>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMSFacade/GetReceiveWMSStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSStatus>>>();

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

        [HttpPost("GetReceiveWMSBarcode")]
        public async Task<IActionResult> GetReceiveWMSBarcode([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSMasterItem> data)
        {
            ResultModel<List<ReceiveWMSMasterItem>> res = new ResultModel<List<ReceiveWMSMasterItem>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSMasterItem>>($"api/ReceiveWMSFacade/GetReceiveWMSBarcode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSMasterItem>>>();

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

        [HttpPost("GetReceiveWMSHeaderByTrailerId")]
        public async Task<IActionResult> GetReceiveWMSHeaderByTrailerId([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<ReceiveWMSHeader> res = new ResultModel<ReceiveWMSHeader>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSFacade/GetReceiveWMSHeaderByTrailerId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeader>>();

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

        [HttpPost("GetReceiveWMSCheckerByUser")]
        public async Task<IActionResult> GetReceiveWMSCheckerByUser([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/GetReceiveWMSCheckerByUser", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        [HttpPost("GetReceiveWMSCheckerByUserPage")]
        public async Task<IActionResult> GetReceiveWMSCheckerByUserPage([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSFacade/GetReceiveWMSCheckerByUserPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        [HttpPost("GetReceiveWMSCheckerByUserPageTotal")]
        public async Task<IActionResult> GetReceiveWMSCheckerByUserPageTotal([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSFacade/GetReceiveWMSCheckerByUserPageTotal", data);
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

        [HttpPost("GetReceiveWMSCheckLicencePlate")]
        public async Task<IActionResult> GetReceiveWMSCheckLicencePlate([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/GetReceiveWMSCheckLicencePlate", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        [HttpPost("GetReceiveWMSSCALE")]
        public async Task<IActionResult> GetReceiveWMSSCALE([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSScaleData> data)
        {
            ResultModel<List<ReceiveWMSScaleData>> res = new ResultModel<List<ReceiveWMSScaleData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSScaleData>>($"api/ReceiveWMSFacade/GetReceiveWMSSCALE", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSScaleData>>>();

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

        [HttpPost("GetReceiveWMSCheckTrailerId")]
        public async Task<IActionResult> GetReceiveWMSCheckTrailerId([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSFacade/GetReceiveWMSCheckTrailerId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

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
                    res.Data = false;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetReceiveWMSDetailDownload")]
        public async Task<IActionResult> GetReceiveWMSDetailDownload([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSDetailDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSDetailDownload>>($"api/ReceiveWMSFacade/GetReceiveWMSDetailDownload", data);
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

        [HttpPost("GetReceiveWMSCheckerDownload")]
        public async Task<IActionResult> GetReceiveWMSCheckerDownload([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSCheckerDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSCheckerDownload>>($"api/ReceiveWMSFacade/GetReceiveWMSCheckerDownload", data);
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

        [HttpPost("GetReceiveDataTrailer")]
        public async Task<IActionResult> GetReceiveDataTrailer([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSReportReceiptTrailer> data)
        {
            ResultModel<List<ReceiveWMSReportReceiptTrailer>> res = new ResultModel<List<ReceiveWMSReportReceiptTrailer>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSReportReceiptTrailer>>($"api/ReceiveWMSFacade/GetReceiveDataTrailer", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSReportReceiptTrailer>>>();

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

        [HttpPost("GetReceiveDataTrailerAddReceipt")]
        public async Task<IActionResult> GetReceiveDataTrailerAddReceipt([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSReportReceiptTrailer> data)
        {
            ResultModel<List<ReceiveWMSReportReceiptTrailer>> res = new ResultModel<List<ReceiveWMSReportReceiptTrailer>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSReportReceiptTrailer>>($"api/ReceiveWMSFacade/GetReceiveDataTrailerAddReceipt", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSReportReceiptTrailer>>>();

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

        [HttpPost("GetReceiveDataDispCode")]
        public async Task<IActionResult> GetReceiveDataDispCode([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSDispCode> data)
        {
            ResultModel<List<ReceiveWMSDispCode>> res = new ResultModel<List<ReceiveWMSDispCode>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSDispCode>>($"api/ReceiveWMSFacade/GetReceiveDataDispCode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSDispCode>>>();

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

        [HttpPost("GetReceiveWMSTemplateUploadTrailer")]
        public async Task<IActionResult> GetReceiveWMSTemplateUploadTrailer([FromHeader(Name = "Authorization")] string token, QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMSFacade/GetReceiveWMSTemplateUploadTrailer", data);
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

        [HttpPost("GetReceiveWMSTemplateUOM")]
        public async Task<IActionResult> GetReceiveWMSTemplateUOM([FromHeader(Name = "Authorization")] string token, QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMSFacade/GetReceiveWMSTemplateUOM", data);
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

        [HttpPost("GetReceiveWMSSCALEItemUOMNewPage")]
        public async Task<IActionResult> GetReceiveWMSSCALEItemUOMNewPage([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<List<ReceiveWMSItemUOM>> res = new ResultModel<List<ReceiveWMSItemUOM>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSFacade/GetReceiveWMSSCALEItemUOMNewPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSItemUOM>>>();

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

        [HttpPost("GetReceiveWMSSCALEItemUOMNewPageTotal")]
        public async Task<IActionResult> GetReceiveWMSSCALEItemUOMNewPageTotal([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSFacade/GetReceiveWMSSCALEItemUOMNewPageTotal", data);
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

        [HttpPost("ReceiveWMSSCALEItemUOMUpdatePage")]
        public async Task<IActionResult> ReceiveWMSSCALEItemUOMUpdatePage([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<List<ReceiveWMSItemUOM>> res = new ResultModel<List<ReceiveWMSItemUOM>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSFacade/ReceiveWMSSCALEItemUOMUpdatePage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSItemUOM>>>();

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

        [HttpPost("ReceiveWMSSCALEItemUOMUpdatePageTotal")]
        public async Task<IActionResult> ReceiveWMSSCALEItemUOMUpdatePageTotal([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSFacade/ReceiveWMSSCALEItemUOMUpdatePageTotal", data);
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

        [HttpPost("ReceiveWMSGetReportLPN")]
        public async Task<IActionResult> ReceiveWMSGetReportLPN([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSFacade/ReceiveWMSGetReportLPN", data);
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

        [HttpPost("ReceiveWMSGetReportLPNChecker")]
        public async Task<IActionResult> ReceiveWMSGetReportLPNChecker([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSChecker> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSChecker>>($"api/ReceiveWMSFacade/ReceiveWMSGetReportLPNChecker", data);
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

        #region Insert

        [HttpPost("InsertReceiveWMSChecker")]
        public async Task<IActionResult> InsertReceiveWMSChecker([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/InsertReceiveWMSChecker", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        [HttpPost("InsertReceiveWMSHeaderAndDetail")]
        public async Task<IActionResult> InsertReceiveWMSHeaderAndDetail([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/InsertReceiveWMSHeaderAndDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        [HttpPost("InsertReceiveWMSDetail")]
        public async Task<IActionResult> InsertReceiveWMSDetail([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/InsertReceiveWMSDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        #region Update

        [HttpPost("UpdateReceiveWMSCheckerStatus")]
        public async Task<IActionResult> UpdateReceiveWMSCheckerStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/UpdateReceiveWMSCheckerStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        [HttpPost("UpdateReceiveWMSHeaderStatus")]
        public async Task<IActionResult> UpdateReceiveWMSHeaderStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeader>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSFacade/UpdateReceiveWMSHeaderStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeader>>>();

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

        [HttpPost("UpdateReceiveWMSSCALEStatus")]
        public async Task<IActionResult> UpdateReceiveWMSSCALEStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<QueryModel<ReceiveWMSGeneralModel>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSFacade/UpdateReceiveWMSSCALEStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSGeneralModel>>>();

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

        [HttpPost("UpdateReceiveWMSSCALE")]
        public async Task<IActionResult> UpdateReceiveWMSSCALE([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<QueryModel<ReceiveWMSGeneralModel>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSFacade/UpdateReceiveWMSSCALE", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSGeneralModel>>>();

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

        #region SCALE

        [HttpPost("GetItemUOMs")]
        public async Task<IActionResult> GetItemUOMs([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<SCALEItemUOM>> res = new ResultModel<List<SCALEItemUOM>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/GetItemUOMs", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SCALEItemUOM>>>();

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

        [HttpPost("ContainersValidate")]
        public async Task<IActionResult> ContainersValidate([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<RespondValiedateCont>> res = new ResultModel<List<RespondValiedateCont>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/ContainersValidate", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<RespondValiedateCont>>>();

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

        [HttpPost("receiptcheckin")]
        public async Task<IActionResult> receiptcheckin([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<ReceiveWMSGeneralModel> res = new ResultModel<ReceiveWMSGeneralModel>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                _http.Timeout = TimeSpan.FromMinutes(5);

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSFacade/receiptcheckin", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSGeneralModel>>();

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

        [HttpPost("LocatePending")]
        public async Task<IActionResult> LocatePending([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<ReceiveWMSGeneralModel> res = new ResultModel<ReceiveWMSGeneralModel>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                _http.Timeout = TimeSpan.FromMinutes(5);

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSFacade/LocatePending", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSGeneralModel>>();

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

        [HttpPost("AssignedToTrailerId")]
        public async Task<IActionResult> AssignedToTrailerId([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<ReceiveWMSTrailerData> res = new ResultModel<ReceiveWMSTrailerData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSFacade/AssignedToTrailerId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSTrailerData>>();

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

        [HttpPost("DetailUpdateQty")]
        public async Task<IActionResult> DetailUpdateQty([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<ReceiveWMSHeaderDetail> res = new ResultModel<ReceiveWMSHeaderDetail>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/DetailUpdateQty", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeaderDetail>>();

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

        [HttpPost("DeletedReceiptDetails")]
        public async Task<IActionResult> DeletedReceiptDetails([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<ReceiveWMSHeaderDetail> res = new ResultModel<ReceiveWMSHeaderDetail>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/DeletedReceiptDetails", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeaderDetail>>();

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

        [HttpPost("DeletedReceipt")]
        public async Task<IActionResult> DeletedReceipt([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<ReceiveWMSHeaderDetail> res = new ResultModel<ReceiveWMSHeaderDetail>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSFacade/DeletedReceipt", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeaderDetail>>();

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

        [HttpPost("itemUnitOfMeasuresApiNew")]
        public async Task<IActionResult> itemUnitOfMeasuresApiNew([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<ReceiveWMSItemUOMData> res = new ResultModel<ReceiveWMSItemUOMData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSFacade/itemUnitOfMeasuresApiNew", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSItemUOMData>>();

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

        [HttpPost("itemUnitOfMeasuresApiUpdate")]
        public async Task<IActionResult> itemUnitOfMeasuresApiUpdate([FromHeader(Name = "Authorization")] string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<ReceiveWMSItemUOMData> res = new ResultModel<ReceiveWMSItemUOMData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSFacade/itemUnitOfMeasuresApiUpdate", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSItemUOMData>>();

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

    }
}

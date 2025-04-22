using Irony.Parsing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Shrinkage;
using SupplyChainApplication.Shared.MainModel.Stream;
using static System.Net.WebRequestMethods;

namespace SupplyChainApplication.Server.Controllers
{
    [Route("api/Shrinkage")]
    [ApiController]
    public class ShrinkageController : Controller
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;

        public ShrinkageController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _configuration = config;
            _http.BaseAddress = new Uri(_configuration.GetValue<string>("ConnectionStrings:SCFacade"));
        }

        #region Get

        [HttpPost("ShrinkageGetDCLog_BySiteCodeMY")]
        public async Task<IActionResult> ShrinkageGetDCLog_BySiteCodeMY([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<List<ShrinkageDCLog>> res = new ResultModel<List<ShrinkageDCLog>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageFacade/ShrinkageGetDCLog_BySiteCodeMY", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageDCLog>>>();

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

        [HttpPost("ShrinkageGetDCLog_UI")]
        public async Task<IActionResult> ShrinkageGetDCLog_UI([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<List<ShrinkageDCLog>> res = new ResultModel<List<ShrinkageDCLog>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageFacade/ShrinkageGetDCLog_UI", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageDCLog>>>();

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

        [HttpPost("ShrinkageGetDCLog_UITotalRow")]
        public async Task<IActionResult> ShrinkageGetDCLog_UITotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageFacade/ShrinkageGetDCLog_UITotalRow", data);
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

        [HttpPost("ShrinkageGetTarget_BySiteCodeMY")]
        public async Task<IActionResult> ShrinkageGetTarget_BySiteCodeMY([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<List<ShrinkageTarget>> res = new ResultModel<List<ShrinkageTarget>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageFacade/ShrinkageGetTarget_BySiteCodeMY", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageTarget>>>();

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

        [HttpPost("ShrinkageGetTarget_UI")]
        public async Task<IActionResult> ShrinkageGetTarget_UI([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<List<ShrinkageTarget>> res = new ResultModel<List<ShrinkageTarget>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageFacade/ShrinkageGetTarget_UI", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageTarget>>>();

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

        [HttpPost("ShrinkageGetTarget_UITotalRow")]
        public async Task<IActionResult> ShrinkageGetTarget_UITotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageFacade/ShrinkageGetTarget_UITotalRow", data);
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

        [HttpPost("ShrinkageGetMasterDalkot")]
        public async Task<IActionResult> ShrinkageGetMasterDalkot([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterDalkot> data)
        {
            ResultModel<List<ShrinkageMasterDalkot>> res = new ResultModel<List<ShrinkageMasterDalkot>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDalkot>>($"api/ShrinkageFacade/ShrinkageGetMasterDalkot", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterDalkot>>>();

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

        [HttpPost("ShrinkageGetMasterDCLog")]
        public async Task<IActionResult> ShrinkageGetMasterDCLog([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterDCLog> data)
        {
            ResultModel<List<ShrinkageMasterDCLog>> res = new ResultModel<List<ShrinkageMasterDCLog>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDCLog>>($"api/ShrinkageFacade/ShrinkageGetMasterDCLog", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterDCLog>>>();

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

        [HttpPost("ShrinkageGetMasterKorwil")]
        public async Task<IActionResult> ShrinkageGetMasterKorwil([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterKorwil> data)
        {
            ResultModel<List<ShrinkageMasterKorwil>> res = new ResultModel<List<ShrinkageMasterKorwil>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterKorwil>>($"api/ShrinkageFacade/ShrinkageGetMasterKorwil", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterKorwil>>>();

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

        [HttpPost("ShrinkageGetMasterMonth")]
        public async Task<IActionResult> ShrinkageGetMasterMonth([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterMonth> data)
        {
            ResultModel<List<ShrinkageMasterMonth>> res = new ResultModel<List<ShrinkageMasterMonth>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterMonth>>($"api/ShrinkageFacade/ShrinkageGetMasterMonth", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterMonth>>>();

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

        [HttpPost("ShrinkageGetMasterRM")]
        public async Task<IActionResult> ShrinkageGetMasterRM([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterRM> data)
        {
            ResultModel<List<ShrinkageMasterRM>> res = new ResultModel<List<ShrinkageMasterRM>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterRM>>($"api/ShrinkageFacade/ShrinkageGetMasterRM", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterRM>>>();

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

        [HttpPost("ShrinkageGetMasterSite")]
        public async Task<IActionResult> ShrinkageGetMasterSite([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterSite> data)
        {
            ResultModel<List<ShrinkageMasterSite>> res = new ResultModel<List<ShrinkageMasterSite>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterSite>>($"api/ShrinkageFacade/ShrinkageGetMasterSite", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterSite>>>();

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

        [HttpPost("ShrinkageGetMasterYear")]
        public async Task<IActionResult> ShrinkageGetMasterYear([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterYear> data)
        {
            ResultModel<List<ShrinkageMasterYear>> res = new ResultModel<List<ShrinkageMasterYear>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterYear>>($"api/ShrinkageFacade/ShrinkageGetMasterYear", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterYear>>>();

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

        [HttpPost("ShrinkageGetTemplateTarget")]
        public async Task<IActionResult> ShrinkageGetTemplateTarget([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageFacade/ShrinkageGetTemplateTarget", data);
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

        [HttpPost("ShrinkageGetTemplateDCLog")]
        public async Task<IActionResult> ShrinkageGetTemplateDCLog([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageFacade/ShrinkageGetTemplateDCLog", data);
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


        [HttpPost("ShrinkageGetDCLogDownload")]
        public async Task<IActionResult> ShrinkageGetDCLogDownload([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageFacade/ShrinkageGetDCLogDownload", data);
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

        [HttpPost("ShrinkageGetTargetDownload")]
        public async Task<IActionResult> ShrinkageGetTargetDownload([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageFacade/ShrinkageGetTargetDownload", data);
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

        [HttpPost("ShrinkageInsertDCLog")]
        public async Task<IActionResult> ShrinkageInsertDCLog([FromHeader(Name = "Authorization")] string token, QueryModel<List<ShrinkageDCLog>> data)
        {
            ResultModel<QueryModel<List<ShrinkageDCLog>>> res = new ResultModel<QueryModel<List<ShrinkageDCLog>>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<ShrinkageDCLog>>>($"api/ShrinkageFacade/ShrinkageInsertDCLog", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<List<ShrinkageDCLog>>>>();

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

        [HttpPost("ShrinkageInsertTarget")]
        public async Task<IActionResult> ShrinkageInsertTarget([FromHeader(Name = "Authorization")] string token, QueryModel<List<ShrinkageTarget>> data)
        {
            ResultModel<QueryModel<List<ShrinkageTarget>>> res = new ResultModel<QueryModel<List<ShrinkageTarget>>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<ShrinkageTarget>>>($"api/ShrinkageFacade/ShrinkageInsertTarget", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<List<ShrinkageTarget>>>>();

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

        [HttpPost("ShrinkageInsertMasterSite")]
        public async Task<IActionResult> ShrinkageInsertMasterSite([FromHeader(Name = "Authorization")] string token, QueryModel<List<ShrinkageMasterSite>> data)
        {
            ResultModel<QueryModel<List<ShrinkageMasterSite>>> res = new ResultModel<QueryModel<List<ShrinkageMasterSite>>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<ShrinkageMasterSite>>>($"api/ShrinkageFacade/ShrinkageInsertMasterSite", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<List<ShrinkageMasterSite>>>>();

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

        [HttpPost("ShrinkageInsertMasterDalkot")]
        public async Task<IActionResult> ShrinkageInsertMasterDalkot([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterDalkot> data)
        {
            ResultModel<QueryModel<ShrinkageMasterDalkot>> res = new ResultModel<QueryModel<ShrinkageMasterDalkot>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDalkot>>($"api/ShrinkageFacade/ShrinkageInsertMasterDalkot", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageMasterDalkot>>>();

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

        [HttpPost("ShrinkageInsertMasterDCLog")]
        public async Task<IActionResult> ShrinkageInsertMasterDCLog([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageMasterDCLog>> res = new ResultModel<QueryModel<ShrinkageMasterDCLog>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDCLog>>($"api/ShrinkageFacade/ShrinkageInsertMasterDCLog", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageMasterDCLog>>>();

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

        [HttpPost("ShrinkageInsertMasterKorwil")]
        public async Task<IActionResult> ShrinkageInsertMasterKorwil([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterKorwil> data)
        {
            ResultModel<QueryModel<ShrinkageMasterKorwil>> res = new ResultModel<QueryModel<ShrinkageMasterKorwil>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterKorwil>>($"api/ShrinkageFacade/ShrinkageInsertMasterKorwil", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageMasterKorwil>>>();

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

        [HttpPost("ShrinkageInsertMasterRM")]
        public async Task<IActionResult> ShrinkageInsertMasterRM([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageMasterRM> data)
        {
            ResultModel<QueryModel<ShrinkageMasterRM>> res = new ResultModel<QueryModel<ShrinkageMasterRM>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterRM>>($"api/ShrinkageFacade/ShrinkageInsertMasterRM", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageMasterRM>>>();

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

        [HttpPost("ShrinkageUpdateTarget")]
        public async Task<IActionResult> ShrinkageUpdateTarget([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<QueryModel<ShrinkageTarget>> res = new ResultModel<QueryModel<ShrinkageTarget>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageFacade/ShrinkageUpdateTarget", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageTarget>>>();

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

        #region Delete

        [HttpPost("ShrinkageDeleteTarget")]
        public async Task<IActionResult> ShrinkageDeleteTarget([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<QueryModel<ShrinkageTarget>> res = new ResultModel<QueryModel<ShrinkageTarget>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageFacade/ShrinkageDeleteTarget", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageTarget>>>();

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

        [HttpPost("ShrinkageDeleteDCLog_Site")]
        public async Task<IActionResult> ShrinkageDeleteDCLog_Site([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageDCLog>> res = new ResultModel<QueryModel<ShrinkageDCLog>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageFacade/ShrinkageDeleteDCLog_Site", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageDCLog>>>();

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

        [HttpPost("ShrinkageDeleteDCLog_ALL")]
        public async Task<IActionResult> ShrinkageDeleteDCLog_ALL([FromHeader(Name = "Authorization")] string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageDCLog>> res = new ResultModel<QueryModel<ShrinkageDCLog>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageFacade/ShrinkageDeleteDCLog_ALL", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageDCLog>>>();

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

    }
}

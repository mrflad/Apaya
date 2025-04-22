using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.Shrinkage;
using SCFacade.Services;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System;
using ClosedXML.Excel;
using ClosedXML.Graphics;
using ClosedXML.Excel.Drawings;
using DocumentFormat.OpenXml.Wordprocessing;

namespace SCFacade.Controllers
{

    [Route("api/ShrinkageFacade")]
    [Authorize]
    [ApiController]
    public class ShrinkageController : Controller
    {
        private readonly HttpClient _http;
        //FacadeService facadeService = new FacadeService();
        //CrossDockServices _CDservices = new CrossDockServices();
        string Audience;
        string Issuer;
        string IssuerSigningKey;


        public ShrinkageController(HttpClient http, IConfiguration config)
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


        #region  Get

        [HttpPost("ShrinkageGetDCLog_BySiteCodeMY")]
        public async Task<IActionResult> ShrinkageGetDCLog_BySiteCodeMY(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<List<ShrinkageDCLog>> res = new ResultModel<List<ShrinkageDCLog>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageBR/ShrinkageGetDCLog_BySiteCodeMY", data);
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
        public async Task<IActionResult> ShrinkageGetDCLog_UI(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<List<ShrinkageDCLog>> res = new ResultModel<List<ShrinkageDCLog>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageBR/ShrinkageGetDCLog_UI", data);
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
        public async Task<IActionResult> ShrinkageGetDCLog_UITotalRow(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageBR/ShrinkageGetDCLog_UITotalRow", data);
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
        public async Task<IActionResult> ShrinkageGetTarget_BySiteCodeMY(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<List<ShrinkageTarget>> res = new ResultModel<List<ShrinkageTarget>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageBR/ShrinkageGetTarget_BySiteCodeMY", data);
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
        public async Task<IActionResult> ShrinkageGetTarget_UI(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<List<ShrinkageTarget>> res = new ResultModel<List<ShrinkageTarget>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageBR/ShrinkageGetTarget_UI", data);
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
        public async Task<IActionResult> ShrinkageGetTarget_UITotalRow(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageBR/ShrinkageGetTarget_UITotalRow", data);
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
        public async Task<IActionResult> ShrinkageGetMasterDalkot(QueryModel<ShrinkageMasterDalkot> data)
        {
            ResultModel<List<ShrinkageMasterDalkot>> res = new ResultModel<List<ShrinkageMasterDalkot>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDalkot>>($"api/ShrinkageBR/ShrinkageGetMasterDalkot", data);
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
        public async Task<IActionResult> ShrinkageGetMasterDCLog(QueryModel<ShrinkageMasterDCLog> data)
        {
            ResultModel<List<ShrinkageMasterDCLog>> res = new ResultModel<List<ShrinkageMasterDCLog>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDCLog>>($"api/ShrinkageBR/ShrinkageGetMasterDCLog", data);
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
        public async Task<IActionResult> ShrinkageGetMasterKorwil(QueryModel<ShrinkageMasterKorwil> data)
        {
            ResultModel<List<ShrinkageMasterKorwil>> res = new ResultModel<List<ShrinkageMasterKorwil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterKorwil>>($"api/ShrinkageBR/ShrinkageGetMasterKorwil", data);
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
        public async Task<IActionResult> ShrinkageGetMasterMonth(QueryModel<ShrinkageMasterMonth> data)
        {
            ResultModel<List<ShrinkageMasterMonth>> res = new ResultModel<List<ShrinkageMasterMonth>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterMonth>>($"api/ShrinkageBR/ShrinkageGetMasterMonth", data);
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
        public async Task<IActionResult> ShrinkageGetMasterRM(QueryModel<ShrinkageMasterRM> data)
        {
            ResultModel<List<ShrinkageMasterRM>> res = new ResultModel<List<ShrinkageMasterRM>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterRM>>($"api/ShrinkageBR/ShrinkageGetMasterRM", data);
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
        public async Task<IActionResult> ShrinkageGetMasterSite(QueryModel<ShrinkageMasterSite> data)
        {
            ResultModel<List<ShrinkageMasterSite>> res = new ResultModel<List<ShrinkageMasterSite>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterSite>>($"api/ShrinkageBR/ShrinkageGetMasterSite", data);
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
        public async Task<IActionResult> ShrinkageGetMasterYear(QueryModel<ShrinkageMasterYear> data)
        {
            ResultModel<List<ShrinkageMasterYear>> res = new ResultModel<List<ShrinkageMasterYear>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterYear>>($"api/ShrinkageBR/ShrinkageGetMasterYear", data);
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
        public async Task<IActionResult> ShrinkageGetTemplateTarget(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageBR/ShrinkageGetTemplateTarget", data);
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
        public async Task<IActionResult> ShrinkageGetTemplateDCLog(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageBR/ShrinkageGetTemplateDCLog", data);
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
        public async Task<IActionResult> ShrinkageGetDCLogDownload(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageBR/ShrinkageGetDCLogDownload", data);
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
        public async Task<IActionResult> ShrinkageGetTargetDownload(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageBR/ShrinkageGetTargetDownload", data);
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
        public async Task<IActionResult> ShrinkageInsertDCLog(QueryModel<List<ShrinkageDCLog>> data)
        {
            ResultModel<QueryModel<List<ShrinkageDCLog>>> res = new ResultModel<QueryModel<List<ShrinkageDCLog>>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<List<ShrinkageDCLog>>>($"api/ShrinkageBR/ShrinkageInsertDCLog", data);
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
        public async Task<IActionResult> ShrinkageInsertTarget(QueryModel<List<ShrinkageTarget>> data)
        {
            ResultModel<QueryModel<List<ShrinkageTarget>>> res = new ResultModel<QueryModel<List<ShrinkageTarget>>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<List<ShrinkageTarget>>>($"api/ShrinkageBR/ShrinkageInsertTarget", data);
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
        public async Task<IActionResult> ShrinkageInsertMasterSite(QueryModel<List<ShrinkageMasterSite>> data)
        {
            ResultModel<QueryModel<List<ShrinkageMasterSite>>> res = new ResultModel<QueryModel<List<ShrinkageMasterSite>>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<List<ShrinkageMasterSite>>>($"api/ShrinkageBR/ShrinkageInsertMasterSite", data);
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
        public async Task<IActionResult> ShrinkageInsertMasterDalkot(QueryModel<ShrinkageMasterDalkot> data)
        {
            ResultModel<QueryModel<ShrinkageMasterDalkot>> res = new ResultModel<QueryModel<ShrinkageMasterDalkot>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDalkot>>($"api/ShrinkageBR/ShrinkageInsertMasterDalkot", data);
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
        public async Task<IActionResult> ShrinkageInsertMasterDCLog(QueryModel<ShrinkageMasterDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageMasterDCLog>> res = new ResultModel<QueryModel<ShrinkageMasterDCLog>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDCLog>>($"api/ShrinkageBR/ShrinkageInsertMasterDCLog", data);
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
        public async Task<IActionResult> ShrinkageInsertMasterKorwil(QueryModel<ShrinkageMasterKorwil> data)
        {
            ResultModel<QueryModel<ShrinkageMasterKorwil>> res = new ResultModel<QueryModel<ShrinkageMasterKorwil>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterKorwil>>($"api/ShrinkageBR/ShrinkageInsertMasterKorwil", data);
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
        public async Task<IActionResult> ShrinkageInsertMasterRM(QueryModel<ShrinkageMasterRM> data)
        {
            ResultModel<QueryModel<ShrinkageMasterRM>> res = new ResultModel<QueryModel<ShrinkageMasterRM>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterRM>>($"api/ShrinkageBR/ShrinkageInsertMasterRM", data);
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
        public async Task<IActionResult> ShrinkageUpdateTarget(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<QueryModel<ShrinkageTarget>> res = new ResultModel<QueryModel<ShrinkageTarget>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageBR/ShrinkageUpdateTarget", data);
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
        public async Task<IActionResult> ShrinkageDeleteTarget(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<QueryModel<ShrinkageTarget>> res = new ResultModel<QueryModel<ShrinkageTarget>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/ShrinkageBR/ShrinkageDeleteTarget", data);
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
        public async Task<IActionResult> ShrinkageDeleteDCLog_Site(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageDCLog>> res = new ResultModel<QueryModel<ShrinkageDCLog>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageBR/ShrinkageDeleteDCLog_Site", data);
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
        public async Task<IActionResult> ShrinkageDeleteDCLog_ALL(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageDCLog>> res = new ResultModel<QueryModel<ShrinkageDCLog>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/ShrinkageBR/ShrinkageDeleteDCLog_ALL", data);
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

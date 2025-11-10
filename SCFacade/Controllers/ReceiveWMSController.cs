using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.ReceiveWMS;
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
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.EMMA;
using System.Net.Http.Json;
using static SCFacade.Controllers.CrossDockController;
using Microsoft.Extensions.Caching.Memory;

namespace SCBR.Controllers
{
    [Route("api/ReceiveWMSFacade")]
    [Authorize]
    [ApiController]
    public class ReceiveWMSController : Controller
    {
        private readonly HttpClient _http;
        string Audience;
        string Issuer;
        string IssuerSigningKey;

        private string client_id = string.Empty;
        private string client_secret = string.Empty;
        private string resource = string.Empty;
        private string url = string.Empty;
        private string urlGetItemUOM = string.Empty;
        private string urlreceiptcheckin = string.Empty;
        private string urlLocatedContainer = string.Empty;
        private string urlassignedToTrailerId = string.Empty;
        private string urlDetailUpdateQty = string.Empty;
        private string urlDeletedReceiptDetails = string.Empty;
        private string urlDeletedReceipt = string.Empty;
        private string urlReportTrailer = string.Empty;
        private string urlDispCode = string.Empty;
        private string urlItemUOM = string.Empty;
        private string urlGetReceipt = string.Empty;
        private string urlSaveReceiptHeader = string.Empty;
        private string urlContainersValidate = string.Empty;

        private readonly IMemoryCache _cache;

        ReceiveWMSService ReceiveWMSService = new ReceiveWMSService();

        public ReceiveWMSController(HttpClient http, IConfiguration config, IMemoryCache cache)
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

            client_id = config.GetValue<string>("ScaleAuth:client_id");
            client_secret = config.GetValue<string>("ScaleAuth:client_secret");
            resource = config.GetValue<string>("ScaleAuth:resource");
            url = config.GetValue<string>("ScaleAuth:url");
            urlGetItemUOM = config.GetValue<string>("ScaleAuth:urlGetItemUOM");
            urlItemUOM = config.GetValue<string>("ScaleAuth:ItemUOM");
            urlreceiptcheckin = config.GetValue<string>("ScaleAuth:urlreceiptcheckin");
            urlLocatedContainer = config.GetValue<string>("ScaleAuth:locatedContainer");
            urlassignedToTrailerId = config.GetValue<string>("ScaleAuth:assignedToTrailerId");
            urlDetailUpdateQty = config.GetValue<string>("ScaleAuth:DetailUpdateQty");
            urlDeletedReceiptDetails = config.GetValue<string>("ScaleAuth:DeletedReceiptDetails");
            urlReportTrailer = config.GetValue<string>("BaseUri:ReportServiceReceiptScaleTrailer");
            urlDispCode = config.GetValue<string>("BaseUri:ReportServiceReceiptDispCode");
            urlGetReceipt = config.GetValue<string>("ScaleAuth:GetReceipt");
            urlSaveReceiptHeader = config.GetValue<string>("ScaleAuth:SaveReceiptHeader");
            urlContainersValidate = config.GetValue<string>("ScaleAuth:ContainersValidate");
            urlDeletedReceipt = config.GetValue<string>("ScaleAuth:DeletedReceipt");
            _cache = cache;
        }

        #region Get

        [HttpPost("GetReceiveWMSHeaderStatus")]
        public async Task<IActionResult> GetReceiveWMSHeaderStatus(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSHeader>> res = new ResultModel<List<ReceiveWMSHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSBR/GetReceiveWMSHeaderStatus", data);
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
        public async Task<IActionResult> GetReceiveWMSHeaderPage(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSHeader>> res = new ResultModel<List<ReceiveWMSHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSBR/GetReceiveWMSHeaderPage", data);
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
        public async Task<IActionResult> GetReceiveWMSHeaderPageTotal(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSBR/GetReceiveWMSHeaderPageTotal", data);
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
        public async Task<IActionResult> GetReceiveWMSSCALETrailerIdPage(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<List<ReceiveWMSTrailer>> res = new ResultModel<List<ReceiveWMSTrailer>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSBR/GetReceiveWMSSCALETrailerIdPage", data);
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
        public async Task<IActionResult> GetReceiveWMSSCALETrailerIdPageTotal(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSBR/GetReceiveWMSSCALETrailerIdPageTotal", data);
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
        public async Task<IActionResult> GetReceiveWMSHeader(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<ReceiveWMSHeader> res = new ResultModel<ReceiveWMSHeader>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSBR/GetReceiveWMSHeader", data);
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
        public async Task<IActionResult> GetReceiveWMSChecker(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSBR/GetReceiveWMSChecker", data);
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
        public async Task<IActionResult> GetReceiveWMSDetail(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSDetail>> res = new ResultModel<List<ReceiveWMSDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSBR/GetReceiveWMSDetail", data);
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
        public async Task<IActionResult> GetReceiveWMSStatus(QueryModel<string> data)
        {
            ResultModel<List<ReceiveWMSStatus>> res = new ResultModel<List<ReceiveWMSStatus>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMSBR/GetReceiveWMSStatus", data);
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
        public async Task<IActionResult> GetReceiveWMSBarcode(QueryModel<ReceiveWMSMasterItem> data)
        {
            ResultModel<List<ReceiveWMSMasterItem>> res = new ResultModel<List<ReceiveWMSMasterItem>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSMasterItem>>($"api/ReceiveWMSBR/GetReceiveWMSBarcode", data);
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
        public async Task<IActionResult> GetReceiveWMSHeaderByTrailerId(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<ReceiveWMSHeader> res = new ResultModel<ReceiveWMSHeader>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSBR/GetReceiveWMSHeaderByTrailerId", data);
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
        public async Task<IActionResult> GetReceiveWMSCheckerByUser(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSBR/GetReceiveWMSCheckerByUser", data);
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
        public async Task<IActionResult> GetReceiveWMSCheckerByUserPage(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSBR/GetReceiveWMSCheckerByUserPage", data);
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
        public async Task<IActionResult> GetReceiveWMSCheckerByUserPageTotal(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSBR/GetReceiveWMSCheckerByUserPageTotal", data);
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
        public async Task<IActionResult> GetReceiveWMSCheckLicencePlate(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSBR/GetReceiveWMSCheckLicencePlate", data);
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
        public async Task<IActionResult> GetReceiveWMSSCALE(QueryModel<ReceiveWMSScaleData> data)
        {
            ResultModel<List<ReceiveWMSScaleData>> res = new ResultModel<List<ReceiveWMSScaleData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSScaleData>>($"api/ReceiveWMSBR/GetReceiveWMSSCALE", data);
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
        public async Task<IActionResult> GetReceiveWMSCheckTrailerId(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSBR/GetReceiveWMSCheckTrailerId", data);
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
        public async Task<IActionResult> GetReceiveWMSDetailDownload(QueryModel<ReceiveWMSDetailDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSDetailDownload>>($"api/ReceiveWMSBR/GetReceiveWMSDetailDownload", data);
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
        public async Task<IActionResult> GetReceiveWMSCheckerDownload(QueryModel<ReceiveWMSCheckerDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSCheckerDownload>>($"api/ReceiveWMSBR/GetReceiveWMSCheckerDownload", data);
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
        public async Task<IActionResult> GetReceiveDataTrailer(QueryModel<ReceiveWMSReportReceiptTrailer> data)
        {
            ResultModel<List<ReceiveWMSReportReceiptTrailer>> res = new ResultModel<List<ReceiveWMSReportReceiptTrailer>>();
            IActionResult actionResult = null;
            int tmpVal = 7;

            List<ReceiveWMSReportReceiptTrailer> daataVal = new List<ReceiveWMSReportReceiptTrailer>();
            string DateNow = DateTime.Now.ToString("yyyy-MM-dd");
            string DateNowMinus = DateTime.Now.AddDays(-1000).ToString("yyyy-MM-dd");
            string url = urlReportTrailer + data.Data.Warehouse + "&Sdate=" + DateNowMinus + "+&Edate=" + DateNow + "&TRAILER_ID=" + data.Data.TrailerId + "&rs:Format=EXCELOPENXML";

            try
            {
                var response = await _http.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsByteArrayAsync();
                    using (var ms = new MemoryStream(stream))
                    {
                        var loadOptions = new ClosedXML.Excel.LoadOptions
                        {
                            GraphicEngine = NoGraphicsEngine.Instance
                        };

                        using (var workbook = new XLWorkbook(ms, loadOptions))
                        {
                            var worksheet = workbook.Worksheet(1);
                            while (true)
                            {
                                tmpVal++;

                                ReceiveWMSReportReceiptTrailer dd = new ReceiveWMSReportReceiptTrailer();
                                if (!string.IsNullOrWhiteSpace(worksheet.Cell("A" + tmpVal).Value.ToString()))
                                {
                                    decimal dataVal = decimal.TryParse(worksheet.Cell("J" + tmpVal)?.Value.ToString(), out var ChkVal) ? ChkVal : 0;
                                    if (dataVal > 0)
                                    {

                                        dd.Warehouse = worksheet.Cell("A" + tmpVal).Value.ToString();
                                        dd.ReceiptId = worksheet.Cell("B" + tmpVal).Value.ToString();
                                        dd.ReceiptType = worksheet.Cell("C" + tmpVal).Value.ToString();

                                        int intVal;
                                        dd.ErpOrderLineNum = int.TryParse(worksheet.Cell("D" + tmpVal).Value.ToString(), out intVal) ? intVal : 0;

                                        dd.Item = worksheet.Cell("E" + tmpVal).Value.ToString();
                                        dd.ItemDesc = worksheet.Cell("F" + tmpVal).Value.ToString();
                                        dd.Company = worksheet.Cell("G" + tmpVal).Value.ToString();

                                        decimal decVal;
                                        dd.OriginalTotalQuantityPO = decimal.TryParse(worksheet.Cell("H" + tmpVal).Value.ToString(), out decVal) ? decVal : 0;
                                        dd.TotalQty = decimal.TryParse(worksheet.Cell("I" + tmpVal).Value.ToString(), out decVal) ? decVal : 0;
                                        dd.OpenQty = decimal.TryParse(worksheet.Cell("J" + tmpVal).Value.ToString(), out decVal) ? decVal : 0;
                                        dd.ReceivedQty = decimal.TryParse(worksheet.Cell("K" + tmpVal).Value.ToString(), out decVal) ? decVal : 0;

                                        dd.UOM = worksheet.Cell("L" + tmpVal).Value.ToString();
                                        dd.PurchaseOrderId = worksheet.Cell("M" + tmpVal).Value.ToString();

                                        dd.InternalOrderLineNumber = int.TryParse(worksheet.Cell("N" + tmpVal).Value.ToString(), out intVal) ? intVal : 0;
                                        dd.PurchaseOrderLineNumber = int.TryParse(worksheet.Cell("O" + tmpVal).Value.ToString(), out intVal) ? intVal : 0;
                                        dd.InternalReceiptNum = int.TryParse(worksheet.Cell("P" + tmpVal).Value.ToString(), out intVal) ? intVal : 0;
                                        dd.InternalReceiptLineNum = int.TryParse(worksheet.Cell("Q" + tmpVal).Value.ToString(), out intVal) ? intVal : 0;

                                        dd.TrailerId = worksheet.Cell("R" + tmpVal).Value.ToString();
                                        dd.TrailingStatus = worksheet.Cell("S" + tmpVal).Value.ToString();
                                        dd.LeadingStatus = worksheet.Cell("T" + tmpVal).Value.ToString();
                                        dd.SourceId = worksheet.Cell("U" + tmpVal).Value.ToString();
                                        dd.SourceName = worksheet.Cell("W" + tmpVal).Value.ToString();
                                        dd.LotControlled = worksheet.Cell("X" + tmpVal).Value.ToString();
                                        dd.Notes = worksheet.Cell("Y" + tmpVal).Value.ToString();

                                        dd.UserDef1 = worksheet.Cell("Z" + tmpVal).Value.ToString() ?? "";
                                        dd.Length = decimal.TryParse(worksheet.Cell("AA" + tmpVal).Value.ToString(), out decimal valLength) ? valLength : 0;
                                        dd.Width = decimal.TryParse(worksheet.Cell("AB" + tmpVal).Value.ToString(), out decimal valWidth) ? valWidth : 0;
                                        dd.Height = decimal.TryParse(worksheet.Cell("AC" + tmpVal).Value.ToString(), out decimal valHeight) ? valHeight : 0;
                                        dd.DimensionUm = worksheet.Cell("AD" + tmpVal).Value.ToString() ?? "";
                                        dd.Volume = decimal.TryParse(worksheet.Cell("AE" + tmpVal).Value.ToString(), out decimal valVolume) ? valVolume : 0;
                                        dd.TotalVolume = decimal.TryParse(worksheet.Cell("AF" + tmpVal).Value.ToString(), out decimal valTotalVolume) ? valTotalVolume : 0;
                                        dd.Weight = decimal.TryParse(worksheet.Cell("AG" + tmpVal).Value.ToString(), out decimal valWeight) ? valWeight : 0;
                                        dd.WeightUm = worksheet.Cell("AH" + tmpVal).Value.ToString() ?? "";
                                        dd.TotalWeight = decimal.TryParse(worksheet.Cell("AI" + tmpVal).Value.ToString(), out decimal valTotalWeight) ? valTotalWeight : 0;
                                        dd.ItemCategory1 = worksheet.Cell("AJ" + tmpVal).Value.ToString() ?? string.Empty;
                                        dd.ItemCategory2 = worksheet.Cell("AK" + tmpVal).Value.ToString() ?? string.Empty;
                                        dd.ItemCategory3 = worksheet.Cell("AL" + tmpVal).Value.ToString() ?? string.Empty;
                                        dd.ItemCategory4 = worksheet.Cell("AM" + tmpVal).Value.ToString() ?? string.Empty;
                                        dd.ItemCategory5 = worksheet.Cell("AN" + tmpVal).Value.ToString() ?? string.Empty;
                                        dd.ItemCategory6 = worksheet.Cell("AO" + tmpVal).Value.ToString() ?? string.Empty;
                                        dd.NoSuratJalan = worksheet.Cell("AP" + tmpVal).Value.ToString() ?? string.Empty;



                                        daataVal.Add(dd);
                                    }
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                    }

                    res.Data = daataVal;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    actionResult = BadRequest("Connection failure reporting seervice..");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return actionResult;
        }

        [HttpPost("GetReceiveDataTrailerAddReceipt")]
        public async Task<IActionResult> GetReceiveDataTrailerAddReceipt(QueryModel<ReceiveWMSReportReceiptTrailer> data)
        {
            ResultModel<List<ReceiveWMSReportReceiptTrailer>> res = new ResultModel<List<ReceiveWMSReportReceiptTrailer>>();
            IActionResult actionResult = null;
            int tmpVal = 7;

            List<ReceiveWMSReportReceiptTrailer> daataVal = new List<ReceiveWMSReportReceiptTrailer>();
            string DateNow = DateTime.Now.ToString("yyyy-MM-dd");
            string DateNowMinus = DateTime.Now.AddDays(-1000).ToString("yyyy-MM-dd");
            string url = urlReportTrailer + data.Data.Warehouse + "&Sdate=" + DateNowMinus + "+&Edate=" + DateNow + "&TRAILER_ID=" + data.Data.TrailerId + "&rs:Format=EXCELOPENXML";

            try
            {
                var response = await _http.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsByteArrayAsync();
                    using (var ms = new MemoryStream(stream))
                    {
                        var loadOptions = new ClosedXML.Excel.LoadOptions
                        {
                            GraphicEngine = NoGraphicsEngine.Instance
                        };

                        using (var workbook = new XLWorkbook(ms, loadOptions))
                        {
                            var worksheet = workbook.Worksheet(1);
                            while (true)
                            {
                                tmpVal++;

                                ReceiveWMSReportReceiptTrailer dd = new ReceiveWMSReportReceiptTrailer();
                                if (!string.IsNullOrWhiteSpace(worksheet.Cell("A" + tmpVal).Value.ToString()))
                                {
                                    decimal dataVal = decimal.TryParse(worksheet.Cell("J" + tmpVal)?.Value.ToString(), out var ChkVal) ? ChkVal : 0;
                                    if (dataVal > 0)
                                    {
                                        if (worksheet.Cell("B" + tmpVal).Value.ToString() == data.Data.ReceiptId)
                                        {
                                            dd.Warehouse = worksheet.Cell("A" + tmpVal).Value.ToString();
                                            dd.ReceiptId = worksheet.Cell("B" + tmpVal).Value.ToString();
                                            dd.ReceiptType = worksheet.Cell("C" + tmpVal).Value.ToString();

                                            int intVal;
                                            dd.ErpOrderLineNum = int.TryParse(worksheet.Cell("D" + tmpVal).Value.ToString(), out intVal) ? intVal : 0;

                                            dd.Item = worksheet.Cell("E" + tmpVal).Value.ToString();
                                            dd.ItemDesc = worksheet.Cell("F" + tmpVal).Value.ToString();
                                            dd.Company = worksheet.Cell("G" + tmpVal).Value.ToString();

                                            decimal decVal;
                                            dd.OriginalTotalQuantityPO = decimal.TryParse(worksheet.Cell("H" + tmpVal).Value.ToString(), out decVal) ? decVal : 0;
                                            dd.TotalQty = decimal.TryParse(worksheet.Cell("I" + tmpVal).Value.ToString(), out decVal) ? decVal : 0;
                                            dd.OpenQty = decimal.TryParse(worksheet.Cell("J" + tmpVal).Value.ToString(), out decVal) ? decVal : 0;
                                            dd.ReceivedQty = decimal.TryParse(worksheet.Cell("K" + tmpVal).Value.ToString(), out decVal) ? decVal : 0;

                                            dd.UOM = worksheet.Cell("L" + tmpVal).Value.ToString();
                                            dd.PurchaseOrderId = worksheet.Cell("M" + tmpVal).Value.ToString();

                                            dd.InternalOrderLineNumber = int.TryParse(worksheet.Cell("N" + tmpVal).Value.ToString(), out intVal) ? intVal : 0;
                                            dd.PurchaseOrderLineNumber = int.TryParse(worksheet.Cell("O" + tmpVal).Value.ToString(), out intVal) ? intVal : 0;
                                            dd.InternalReceiptNum = int.TryParse(worksheet.Cell("P" + tmpVal).Value.ToString(), out intVal) ? intVal : 0;
                                            dd.InternalReceiptLineNum = int.TryParse(worksheet.Cell("Q" + tmpVal).Value.ToString(), out intVal) ? intVal : 0;

                                            dd.TrailerId = worksheet.Cell("R" + tmpVal).Value.ToString();
                                            dd.TrailingStatus = worksheet.Cell("S" + tmpVal).Value.ToString();
                                            dd.LeadingStatus = worksheet.Cell("T" + tmpVal).Value.ToString();
                                            dd.SourceId = worksheet.Cell("U" + tmpVal).Value.ToString();
                                            dd.SourceName = worksheet.Cell("W" + tmpVal).Value.ToString();
                                            dd.LotControlled = worksheet.Cell("X" + tmpVal).Value.ToString();
                                            dd.Notes = worksheet.Cell("Y" + tmpVal).Value.ToString();

                                            dd.UserDef1 = worksheet.Cell("Z" + tmpVal).Value.ToString() ?? "";
                                            dd.Length = decimal.TryParse(worksheet.Cell("AA" + tmpVal).Value.ToString(), out decimal valLength) ? valLength : 0;
                                            dd.Width = decimal.TryParse(worksheet.Cell("AB" + tmpVal).Value.ToString(), out decimal valWidth) ? valWidth : 0;
                                            dd.Height = decimal.TryParse(worksheet.Cell("AC" + tmpVal).Value.ToString(), out decimal valHeight) ? valHeight : 0;
                                            dd.DimensionUm = worksheet.Cell("AD" + tmpVal).Value.ToString() ?? "";
                                            dd.Volume = decimal.TryParse(worksheet.Cell("AE" + tmpVal).Value.ToString(), out decimal valVolume) ? valVolume : 0;
                                            dd.TotalVolume = decimal.TryParse(worksheet.Cell("AF" + tmpVal).Value.ToString(), out decimal valTotalVolume) ? valTotalVolume : 0;
                                            dd.Weight = decimal.TryParse(worksheet.Cell("AG" + tmpVal).Value.ToString(), out decimal valWeight) ? valWeight : 0;
                                            dd.WeightUm = worksheet.Cell("AH" + tmpVal).Value.ToString() ?? "";
                                            dd.TotalWeight = decimal.TryParse(worksheet.Cell("AI" + tmpVal).Value.ToString(), out decimal valTotalWeight) ? valTotalWeight : 0;
                                            dd.ItemCategory1 = worksheet.Cell("AJ" + tmpVal).Value.ToString() ?? string.Empty;
                                            dd.ItemCategory2 = worksheet.Cell("AK" + tmpVal).Value.ToString() ?? string.Empty;
                                            dd.ItemCategory3 = worksheet.Cell("AL" + tmpVal).Value.ToString() ?? string.Empty;
                                            dd.ItemCategory4 = worksheet.Cell("AM" + tmpVal).Value.ToString() ?? string.Empty;
                                            dd.ItemCategory5 = worksheet.Cell("AN" + tmpVal).Value.ToString() ?? string.Empty;
                                            dd.ItemCategory6 = worksheet.Cell("AO" + tmpVal).Value.ToString() ?? string.Empty;
                                            dd.NoSuratJalan = worksheet.Cell("AP" + tmpVal).Value.ToString() ?? string.Empty;

                                            daataVal.Add(dd);
                                        }
                                    }
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                    }

                    res.Data = daataVal;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    actionResult = BadRequest("Connection failure reporting seervice..");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return actionResult;
        }

        [HttpPost("GetReceiveDataDispCode")]
        public async Task<IActionResult> GetReceiveDataDispCode(QueryModel<ReceiveWMSDispCode> data)
        {
            ResultModel<List<ReceiveWMSDispCode>> res = new ResultModel<List<ReceiveWMSDispCode>>();
            IActionResult actionResult = null;
            int tmpVal = 4;

            List<ReceiveWMSDispCode> daataVal = new List<ReceiveWMSDispCode>();
            string url = urlDispCode + data.Data.SiteId + "&rs:Format=EXCELOPENXML";

            try
            {
                var response = await _http.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsByteArrayAsync();
                    using (var ms = new MemoryStream(stream))
                    {
                        var loadOptions = new ClosedXML.Excel.LoadOptions
                        {
                            GraphicEngine = NoGraphicsEngine.Instance
                        };

                        using (var workbook = new XLWorkbook(ms, loadOptions))
                        {
                            var worksheet = workbook.Worksheet(1);
                            while (true)
                            {
                                tmpVal++;

                                ReceiveWMSDispCode dd = new ReceiveWMSDispCode();
                                if (!string.IsNullOrWhiteSpace(worksheet.Cell("A" + tmpVal).Value.ToString()))
                                {
                                    dd.Id = worksheet.Cell("A" + tmpVal).Value.ToString();
                                    dd.Description = worksheet.Cell("B" + tmpVal).Value.ToString();
                                    dd.SystemValue = worksheet.Cell("C" + tmpVal).Value.ToString();
                                    dd.SystemCreated = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    dd.Active = worksheet.Cell("E" + tmpVal).Value.ToString();

                                    daataVal.Add(dd);
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                    }

                    res.Data = daataVal;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    actionResult = BadRequest("Connection failure reporting seervice..");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return actionResult;
        }

        [HttpPost("GetReceiveWMSTemplateUploadTrailer")]
        public async Task<IActionResult> GetReceiveWMSTemplateUploadTrailer(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMSBR/GetReceiveWMSTemplateUploadTrailer", data);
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
        public async Task<IActionResult> GetReceiveWMSTemplateUOM(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMSBR/GetReceiveWMSTemplateUOM", data);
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
        public async Task<IActionResult> GetReceiveWMSSCALEItemUOMNewPage(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<List<ReceiveWMSItemUOM>> res = new ResultModel<List<ReceiveWMSItemUOM>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSBR/GetReceiveWMSSCALEItemUOMNewPage", data);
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
        public async Task<IActionResult> GetReceiveWMSSCALEItemUOMNewPageTotal(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSBR/GetReceiveWMSSCALEItemUOMNewPageTotal", data);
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
        public async Task<IActionResult> ReceiveWMSSCALEItemUOMUpdatePage(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<List<ReceiveWMSItemUOM>> res = new ResultModel<List<ReceiveWMSItemUOM>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSBR/ReceiveWMSSCALEItemUOMUpdatePage", data);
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
        public async Task<IActionResult> ReceiveWMSSCALEItemUOMUpdatePageTotal(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSBR/ReceiveWMSSCALEItemUOMUpdatePageTotal", data);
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
        public async Task<IActionResult> ReceiveWMSGetReportLPN(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSBR/ReceiveWMSGetReportLPN", data);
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
        public async Task<IActionResult> ReceiveWMSGetReportLPNChecker(QueryModel<ReceiveWMSChecker> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSChecker>>($"api/ReceiveWMSBR/ReceiveWMSGetReportLPNChecker", data);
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
        public async Task<IActionResult> InsertReceiveWMSChecker(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSBR/InsertReceiveWMSChecker", data);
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
        public async Task<IActionResult> InsertReceiveWMSHeaderAndDetail(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSBR/InsertReceiveWMSHeaderAndDetail", data);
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
        public async Task<IActionResult> InsertReceiveWMSDetail(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSBR/InsertReceiveWMSDetail", data);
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
        public async Task<IActionResult> UpdateReceiveWMSCheckerStatus(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSBR/UpdateReceiveWMSCheckerStatus", data);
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
        public async Task<IActionResult> UpdateReceiveWMSHeaderStatus(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeader>> res = new ResultModel<QueryModel<ReceiveWMSHeader>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSBR/UpdateReceiveWMSHeaderStatus", data);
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
        public async Task<IActionResult> UpdateReceiveWMSSCALEStatus(QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<QueryModel<ReceiveWMSGeneralModel>> res = new ResultModel<QueryModel<ReceiveWMSGeneralModel>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSBR/UpdateReceiveWMSSCALEStatus", data);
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
        public async Task<IActionResult> UpdateReceiveWMSSCALE(QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<QueryModel<ReceiveWMSGeneralModel>> res = new ResultModel<QueryModel<ReceiveWMSGeneralModel>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSBR/UpdateReceiveWMSSCALE", data);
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
        public async Task<IActionResult> GetItemUOMs(QueryModel<ReceiveWMSHeaderDetail> Data)
        {
            ResultModel<List<SCALEItemUOM>> res = new ResultModel<List<SCALEItemUOM>>();
            IActionResult actionResult = null;

            try
            {

                string token = ReceiveWMSService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {
                    urlGetItemUOM = urlGetItemUOM.Replace("zzzzz", Data.Data.ReceiveWMSHeader.Warehouse.ToString());

                    var ValData = await ReceiveWMSService.GetItemUOMs(urlGetItemUOM, Data.Data.ReceiveWMSChecker, token, Data.Data.ReceiveWMSHeader.Warehouse);

                    if (ValData.Count() != 0)
                    {
                        res.Data = ValData;

                        res.isSuccess = true;
                        res.ErrorCode = "00";
                        res.ErrorMessage = string.Empty;

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = null;

                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "No Data";

                        actionResult = Ok(res);
                    }
                }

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

        [HttpPost("ContainersValidate")]
        public async Task<IActionResult> ContainersValidate(QueryModel<ReceiveWMSHeaderDetail> Data)
        {
            ResultModel<List<RespondValiedateCont>> res = new ResultModel<List<RespondValiedateCont>>();
            IActionResult actionResult = null;

            try
            {

                string token = ReceiveWMSService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {
                    urlContainersValidate = urlContainersValidate.Replace("zzzzz", Data.Data.ReceiveWMSHeader.Warehouse.ToString());

                    var ValData = await ReceiveWMSService.ContainersValidate(urlContainersValidate, Data.Data.ReceiveWMSChecker, token, Data.Data.ReceiveWMSHeader.Warehouse);

                    if (ValData.Count() != 0)
                    {
                        res.Data = ValData;

                        res.isSuccess = true;
                        res.ErrorCode = "00";
                        res.ErrorMessage = string.Empty;

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = null;

                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "No Data";

                        actionResult = Ok(res);
                    }
                }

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

        [HttpPost("receiptcheckin")]
        public async Task<IActionResult> receiptcheckin(QueryModel<ReceiveWMSGeneralModel> Data)
        {
            ResultModel<ReceiveWMSGeneralModel> res = new ResultModel<ReceiveWMSGeneralModel>();
            IActionResult actionResult = null;

            try
            {

                if (_cache.TryGetValue(Data.userAction, out _))
                {
                    return Ok(new { isSuccess = true, message = "Duplicate request ignored" });
                }

                _cache.Set(Data.userAction, true, TimeSpan.FromMinutes(5));

                string token = ReceiveWMSService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {
                    urlreceiptcheckin = urlreceiptcheckin.Replace("zzzzz", Data.Data.Warehouse.ToString());
                    urlLocatedContainer = urlLocatedContainer.Replace("zzzzz", Data.Data.Warehouse.ToString());

                    ReceiveWMSGeneralModel ResultData = await ReceiveWMSService.receiptcheckin(urlreceiptcheckin, Data.Data, token, Data.userEmail);

                    bool CheckVal = ResultData.ReceiveWMSScaleData.All(x => x.Status == 7);
                    if (CheckVal == true)
                    {
                        ResultData = await ReceiveWMSService.LocatedContainer(urlLocatedContainer, Data.Data, token, Data.userEmail);
                    }


                    QueryModel<ReceiveWMSGeneralModel> newVal = new();
                    newVal.Data = ResultData;

                    var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSBR/InsertReceiveWMSSCALETracking", newVal);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSGeneralModel>>>();

                    res.Data = respBody.Data.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);


                }
                else
                {
                    res.Data = null;

                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "No Data";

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
        public async Task<IActionResult> LocatePending(QueryModel<ReceiveWMSGeneralModel> Data)
        {
            ResultModel<ReceiveWMSGeneralModel> res = new ResultModel<ReceiveWMSGeneralModel>();
            IActionResult actionResult = null;

            try
            {
                string token = ReceiveWMSService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {
                    urlLocatedContainer = urlLocatedContainer.Replace("zzzzz", Data.Data.Warehouse.ToString());

                    Data.Data = await ReceiveWMSService.LocatedContainer(urlLocatedContainer, Data.Data, token, Data.userEmail);
                 
                    QueryModel<ReceiveWMSGeneralModel> newVal = new();
                    newVal.Data = Data.Data;

                    var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSBR/InsertReceiveWMSSCALETracking", newVal);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSGeneralModel>>>();

                    res.Data = respBody.Data.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);


                }
                else
                {
                    res.Data = null;

                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "No Data";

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
        public async Task<IActionResult> AssignedToTrailerId(QueryModel<ReceiveWMSTrailerData> Data)
        {
            ResultModel<ReceiveWMSTrailerData> res = new ResultModel<ReceiveWMSTrailerData>();
            IActionResult actionResult = null;

            try
            {
                string token = ReceiveWMSService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {
                    //urlassignedToTrailerId = urlassignedToTrailerId.Replace("zzzzz", Data.Data.ReceiveWMSTrailer.First().Warehouse.ToString());

                    //Data.Data = await ReceiveWMSService.AssignedToTrailerId(urlassignedToTrailerId, Data.Data, token, Data.userEmail);


                    urlGetReceipt = urlGetReceipt.Replace("zzzzz", Data.Data.ReceiveWMSTrailer.First().Warehouse.ToString());
                    urlSaveReceiptHeader = urlSaveReceiptHeader.Replace("zzzzz", Data.Data.ReceiveWMSTrailer.First().Warehouse.ToString());

                    Data.Data = await ReceiveWMSService.SaveReceiptHeader(urlGetReceipt, urlSaveReceiptHeader, Data.Data, token, Data.userEmail);



                    var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSBR/InsertReceiveWMSSCALETrailerId", Data);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSTrailerData>>>();

                    res.Data = respBody.Data.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);

                }
                else
                {
                    res.Data = null;

                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "No Data";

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
        public async Task<IActionResult> DetailUpdateQty(QueryModel<ReceiveWMSHeaderDetail> Data)
        {
            ResultModel<ReceiveWMSHeaderDetail> res = new ResultModel<ReceiveWMSHeaderDetail>();
            IActionResult actionResult = null;

            try
            {
                string token = ReceiveWMSService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {
                    urlDetailUpdateQty = urlDetailUpdateQty.Replace("zzzzz", Data.Data.ReceiveWMSHeader.Warehouse.ToString());

                    Data.Data = await ReceiveWMSService.DetailUpdateQty(urlDetailUpdateQty, Data.Data, token, Data.userEmail);

                    var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSBR/UpdateReceiveWMSDetail", Data);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

                    res.Data = respBody.Data.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);

                }
                else
                {
                    res.Data = null;

                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "No Data";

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
        public async Task<IActionResult> DeletedReceiptDetails(QueryModel<ReceiveWMSHeaderDetail> Data)
        {
            ResultModel<ReceiveWMSHeaderDetail> res = new ResultModel<ReceiveWMSHeaderDetail>();
            IActionResult actionResult = null;

            try
            {
                string token = ReceiveWMSService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {
                    urlDeletedReceiptDetails = urlDeletedReceiptDetails.Replace("zzzzz", Data.Data.ReceiveWMSHeader.Warehouse.ToString());

                    Data.Data = await ReceiveWMSService.DeletedReceiptDetails(urlDeletedReceiptDetails, Data.Data, token, Data.userEmail);

                    var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSBR/UpdateReceiveWMSDetailStatus", Data);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

                    res.Data = respBody.Data.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);

                }
                else
                {
                    res.Data = null;

                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "No Data";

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
        public async Task<IActionResult> DeletedReceipt(QueryModel<ReceiveWMSHeaderDetail> Data)
        {
            ResultModel<ReceiveWMSHeaderDetail> res = new ResultModel<ReceiveWMSHeaderDetail>();
            IActionResult actionResult = null;

            try
            {
                string token = ReceiveWMSService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {
                    urlDeletedReceipt = urlDeletedReceipt.Replace("zzzzz", Data.Data.ReceiveWMSHeader.Warehouse.ToString());

                    Data.Data = await ReceiveWMSService.DeletedReceipt(urlDeletedReceipt, Data.Data, token, Data.userEmail);

                    var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSBR/UpdateReceiveWMSDetailStatus", Data);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

                    res.Data = respBody.Data.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);

                }
                else
                {
                    res.Data = null;

                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "No Data";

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
        public async Task<IActionResult> itemUnitOfMeasuresApiNew(QueryModel<ReceiveWMSItemUOMData> Data)
        {
            ResultModel<ReceiveWMSItemUOMData> res = new ResultModel<ReceiveWMSItemUOMData>();
            IActionResult actionResult = null;

            try
            {
                string token = ReceiveWMSService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {
                    urlItemUOM = urlItemUOM.Replace("zzzzz", Data.Data.ReceiveWMSItemUOM.First().SiteId.ToString());

                    Data.Data = await ReceiveWMSService.itemUnitOfMeasuresApiNew(urlItemUOM, Data.Data, token, Data.userEmail);


                    var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSBR/InsertReceiveWMSSCALEItemUOMNew", Data);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSItemUOMData>>>();

                    res.Data = respBody.Data.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);

                }
                else
                {
                    res.Data = null;

                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "No Data";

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
        public async Task<IActionResult> itemUnitOfMeasuresApiUpdate(QueryModel<ReceiveWMSItemUOMData> Data)
        {
            ResultModel<ReceiveWMSItemUOMData> res = new ResultModel<ReceiveWMSItemUOMData>();
            IActionResult actionResult = null;

            try
            {
                string token = ReceiveWMSService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {
                    urlItemUOM = urlItemUOM.Replace("zzzzz", Data.Data.ReceiveWMSItemUOM.First().SiteId.ToString());

                    Data.Data = await ReceiveWMSService.itemUnitOfMeasuresApiUpdate(urlItemUOM, Data.Data, token, Data.userEmail);


                    var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSBR/InsertReceiveWMSSCALEItemUOMUpdate", Data);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSItemUOMData>>>();

                    res.Data = respBody.Data.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);

                }
                else
                {
                    res.Data = null;

                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "No Data";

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

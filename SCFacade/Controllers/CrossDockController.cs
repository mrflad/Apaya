using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.CrossDock;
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
    [Route("api/CrossDockFacade")]
    [Authorize]
    [ApiController]
    public class CrossDockController : Controller
    {
        private readonly HttpClient _http;
        //FacadeService facadeService = new FacadeService();
        CrossDockServices _CDservices = new CrossDockServices();
        string Audience;
        string Issuer;
        string IssuerSigningKey;
        string UserReport;
        string PassReport;
        string Days;
        private string ReportServiceDOWithValue = string.Empty;

        public CrossDockController(HttpClient http, IConfiguration config)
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
            ReportServiceDOWithValue = config.GetValue<string>("BaseUri:ReportServiceDOWithValue");
            UserReport = config.GetValue<string>("Auth:UserReportService");
            PassReport = config.GetValue<string>("Auth:PassReportService");
            Days = config.GetValue<string>("InvoiceDO:days");
        }

        #region Utility

        internal class NoGraphicsEngine : IXLGraphicEngine
        {   
            private NoGraphicsEngine() { }
            public static NoGraphicsEngine Instance { get; } = new();
            public double GetDescent(IXLFontBase font, double dpiY) => default;
            public GlyphBox GetGlyphBox(ReadOnlySpan<int> graphemeCluster, IXLFontBase font, Dpi dpi) => default;
            public double GetMaxDigitWidth(IXLFontBase font, double dpiX) => default;
            public XLPictureInfo GetPictureInfo(Stream imageStream, XLPictureFormat expectedFormat) => default;
            public double GetTextHeight(IXLFontBase font, double dpiY) => default;
            public double GetTextWidth(string text, IXLFontBase font, double dpiX) => default;

        }

        #endregion

        #region Insert

        [HttpPost("InsertCrossDockHeader")]
        public async Task<IActionResult> InsertCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/InsertCrossDockHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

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

        [HttpPost("InsertCrossDockInbondDetail")]
        public async Task<IActionResult> InsertCrossDockInbondDetail(QueryModel<CrossDockInbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDockBR/InsertCrossDockInbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockInbondDetailData>>>();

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

        [HttpPost("InsertCrossDockOutbondDetail")]
        public async Task<IActionResult> InsertCrossDockOutbondDetail(QueryModel<CrossDockOutbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockOutbondDetailData>> res = new ResultModel<QueryModel<CrossDockOutbondDetailData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetailData>>($"api/CrossDockBR/InsertCrossDockOutbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockOutbondDetailData>>>();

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

        [HttpPost("InsertCrossDockTransitInbondDetail")]
        public async Task<IActionResult> InsertCrossDockTransitInbondDetail(QueryModel<CrossDockHeaderTransitData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderTransitData>> res = new ResultModel<QueryModel<CrossDockHeaderTransitData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderTransitData>>($"api/CrossDockBR/InsertCrossDockTransitInbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderTransitData>>>();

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

        [HttpPost("InsertCrossDockTransitOutbondDetail")]
        public async Task<IActionResult> InsertCrossDockTransitOutbondDetail(QueryModel<CrossDockHeaderTransitData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderTransitData>> res = new ResultModel<QueryModel<CrossDockHeaderTransitData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderTransitData>>($"api/CrossDockBR/InsertCrossDockTransitOutbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderTransitData>>>();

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

        [HttpPost("UpdateCrossDockHeader")]
        public async Task<IActionResult> UpdateCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/UpdateCrossDockHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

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

        [HttpPost("UpdateCrossDockInbondDetail")]
        public async Task<IActionResult> UpdateCrossDockInbondDetail(QueryModel<CrossDockInbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDockBR/UpdateCrossDockInbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockInbondDetailData>>>();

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

        [HttpPost("UpdateCrossDockOutbondDetail")]
        public async Task<IActionResult> UpdateCrossDockOutbondDetail(QueryModel<CrossDockOutbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockOutbondDetailData>> res = new ResultModel<QueryModel<CrossDockOutbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetailData>>($"api/CrossDockBR/UpdateCrossDockOutbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockOutbondDetailData>>>();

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

        [HttpPost("UpdateCrossDockHeaderDelivery")]
        public async Task<IActionResult> UpdateCrossDockHeaderDelivery(QueryModel<CrossDockHeaderDelivery> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDelivery>> res = new ResultModel<QueryModel<CrossDockHeaderDelivery>>();
            IActionResult actionResult = null;

            try
            {
                int b = Convert.ToInt32(Days) * -1;
                string endDate = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).ToString("yyyy-MM-dd");
                string startDate = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7).AddDays(b)).ToString("yyyy-MM-dd");
                string Url = ReportServiceDOWithValue + data.Data.FromSiteId + "&SiteIdTo=" + data.Data.ToTransitId + "&StartDate=" + startDate + "&EndDate=" + endDate + "&LoadManifestNo=" + data.Data.NoLM + "&rs:Format=Pipe";


                bool SleepingWithSirens = await _CDservices.CheckLM(data.Data.NoLM, Url, UserReport, PassReport);
                if (SleepingWithSirens)
                {
                    var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDelivery>>($"api/CrossDockBR/UpdateCrossDockHeaderDelivery", data);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDelivery>>>();

                    res.Data = respBody.Data;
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
                    res.ErrorMessage = "Please check LM number";

                    actionResult = BadRequest(res);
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

        [HttpPost("UpdateCrossDockHeaderTransit")]
        public async Task<IActionResult> UpdateCrossDockHeaderTransit(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/UpdateCrossDockHeaderTransit", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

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

        [HttpPost("UpdateCrossDockHeaderDeliveryTransit")]
        public async Task<IActionResult> UpdateCrossDockHeaderDeliveryTransit(QueryModel<CrossDockHeaderDeliveryTransit> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();
            IActionResult actionResult = null;

            try
            {
                int b = Convert.ToInt32(Days) * -1;
                string endDate = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).ToString("yyyy-MM-dd");
                string startDate = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7).AddDays(b)).ToString("yyyy-MM-dd");
                string Url = ReportServiceDOWithValue + data.Data.FromSiteId + "&SiteIdTo=" + data.Data.ToTransitId + "&StartDate=" + startDate + "&EndDate=" + endDate + "&LoadManifestNo=" + data.Data.NoLM + "&rs:Format=Pipe";

                bool SleepingWithSirens = await _CDservices.CheckLM(data.Data.NoLM, Url, UserReport, PassReport);
                if (SleepingWithSirens)
                {
                    var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDockBR/UpdateCrossDockHeaderDeliveryTransit", data);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>>();

                    res.Data = respBody.Data;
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
                    res.ErrorMessage = "Please check LM number";

                    actionResult = BadRequest(res);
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

        [HttpPost("UpdateCrossDockInbondDetailTransit")]
        public async Task<IActionResult> UpdateCrossDockInbondDetailTransit(QueryModel<CrossDockHeaderDeliveryTransit> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDockBR/UpdateCrossDockInbondDetailTransit", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>>();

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

        [HttpPost("UpdateCrossDockOutbondDetailTransit")]
        public async Task<IActionResult> UpdateCrossDockOutbondDetailTransit(QueryModel<CrossDockHeaderDeliveryTransit> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDockBR/UpdateCrossDockOutbondDetailTransit", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>>();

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

        [HttpPost("UpdateCrossDockKoliInbond")]
        public async Task<IActionResult> UpdateCrossDockKoliInbond(QueryModel<CrossDockInbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDockBR/UpdateCrossDockKoliInbond", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockInbondDetailData>>>();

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
        
        [HttpPost("UpdateCrossDockVendor")]
        public async Task<IActionResult> UpdateCrossDockVendor(QueryModel<CrossDockVendor> data)
        {
            ResultModel<QueryModel<CrossDockVendor>> res = new ResultModel<QueryModel<CrossDockVendor>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockVendor>>($"api/CrossDockBR/UpdateCrossDockVendor", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockVendor>>>();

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

        [HttpPost("UpdateVendorCrossDockHeader")]
        public async Task<IActionResult> UpdateVendorCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/UpdateVendorCrossDockHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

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
        [HttpPost("UpdateCrossDockPrice")]
        public async Task<IActionResult> UpdateCrossDockPrice(QueryModel<CrossDockPrice> data)
        {
            ResultModel<QueryModel<CrossDockPrice>> res = new ResultModel<QueryModel<CrossDockPrice>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockPrice>>($"api/CrossDockBR/UpdateCrossDockPrice", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockPrice>>>();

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

        [HttpPost("GetCrossDockHeader")]
        public async Task<IActionResult> GetCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeader>>>();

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

        [HttpPost("GetCrossDockHeaderTotalRow")]
        public async Task<IActionResult> GetCrossDockHeaderTotalRow(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockHeaderTotalRow", data);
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

        [HttpPost("GetCrossDockHeaderTransit")]
        public async Task<IActionResult> GetCrossDockHeaderTransit(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockHeaderTransit", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeader>>>();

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

        [HttpPost("GetCrossDockHeaderTransitTotalRow")]
        public async Task<IActionResult> GetCrossDockHeaderTransitTotalRow(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockHeaderTransitTotalRow", data);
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

        [HttpPost("GetCrossDockHeaderId")]
        public async Task<IActionResult> GetCrossDockHeaderId(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<CrossDockHeader> res = new ResultModel<CrossDockHeader>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockHeaderId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockHeader>>();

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

        [HttpPost("GetCrossDockHeaderIdCode")]
        public async Task<IActionResult> GetCrossDockHeaderIdCode(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<CrossDockHeader> res = new ResultModel<CrossDockHeader>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockHeaderIdCode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockHeader>>();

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

        [HttpPost("GetCrossDockHeaderTR")]
        public async Task<IActionResult> GetCrossDockHeaderTR(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeaderTR>> res = new ResultModel<List<CrossDockHeaderTR>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockHeaderTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeaderTR>>>();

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

        [HttpPost("GetCrossDockHeaderTracking")]
        public async Task<IActionResult> GetCrossDockHeaderTracking(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeaderTracking>> res = new ResultModel<List<CrossDockHeaderTracking>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockHeaderTracking", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeaderTracking>>>();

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

        [HttpPost("GetCrossDockInbondDetail")]
        public async Task<IActionResult> GetCrossDockInbondDetail(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockInbondDetail>> res = new ResultModel<List<CrossDockInbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockBR/GetCrossDockInbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockInbondDetail>>>();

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

        [HttpPost("GetCrossDockInbondDetailNoKoli")]
        public async Task<IActionResult> GetCrossDockInbondDetailNoKoli(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockInbondDetail>> res = new ResultModel<List<CrossDockInbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockBR/GetCrossDockInbondDetailNoKoli", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockInbondDetail>>>();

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

        [HttpPost("GetCrossDockInbondDetailFile")]
        public async Task<IActionResult> GetCrossDockInbondDetailFile(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockTypeFile>> res = new ResultModel<List<CrossDockTypeFile>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockBR/GetCrossDockInbondDetailFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockTypeFile>>>();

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

        [HttpPost("GetCrossDockOutbondDetailFile")]
        public async Task<IActionResult> GetCrossDockOutbondDetailFile(QueryModel<CrossDockOutbondDetail> data)
        {
            ResultModel<List<CrossDockTypeFile>> res = new ResultModel<List<CrossDockTypeFile>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetail>>($"api/CrossDockBR/GetCrossDockOutbondDetailFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockTypeFile>>>();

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

        [HttpPost("GetCrossDockAllFiles")]
        public async Task<IActionResult> GetCrossDockAllFiles(QueryModel<CrossDockHeader> data)
        {
            ResultModel<List<CrossDockTrackingFile>> res = new ResultModel<List<CrossDockTrackingFile>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeader>>($"api/CrossDockBR/GetCrossDockAllFiles", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockTrackingFile>>>();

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

        [HttpPost("GetCrossDockDownloadFile")]
        public async Task<IActionResult> GetCrossDockDownloadFile(QueryModel<CrossDockTypeFile> data)
        {
            ResultModel<CrossDockTypeFile> res = new ResultModel<CrossDockTypeFile>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockTypeFile>>($"api/CrossDockBR/GetCrossDockDownloadFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockTypeFile>>();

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

        [HttpPost("GetCrossDockOutbondDetail")]
        public async Task<IActionResult> GetCrossDockOutbondDetail(QueryModel<CrossDockOutbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetail>>($"api/CrossDockBR/GetCrossDockOutbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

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

        [HttpPost("GetCrossDockOutbondDetailByCrossDockID")]
        public async Task<IActionResult> GetCrossDockOutbondDetailByCrossDockID(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockBR/GetCrossDockOutbondDetailByCrossDockID", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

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

        [HttpPost("GetCrossDockTransitInbondDetailByCrossDockID")]
        public async Task<IActionResult> GetCrossDockTransitInbondDetailByCrossDockID(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockBR/GetCrossDockTransitInbondDetailByCrossDockID", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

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

        [HttpPost("GetCrossDockTransitOutbondDetailByCrossDockID")]
        public async Task<IActionResult> GetCrossDockTransitOutbondDetailByCrossDockID(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockBR/GetCrossDockTransitOutbondDetailByCrossDockID", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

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

        [HttpGet("GetCrossDockVendor")]
        public async Task<IActionResult> GetCrossDockVendor()
        {
            ResultModel<List<CrossDockVendor>> res = new ResultModel<List<CrossDockVendor>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<CrossDockVendor>>>($"api/CrossDockBR/GetCrossDockVendor");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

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

        [HttpPost("GetCrossDockPrice")]
        public async Task<IActionResult> GetCrossDockPrice(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<CrossDockPrice> res = new ResultModel<CrossDockPrice>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockPrice", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockPrice>>();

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

        [HttpPost("GetDataDOWithValue")]
        public async Task<IActionResult> GetDataDOWithValue(QueryModel<CrossDockLMData> data)
        {
            ResultModel<List<CrossDockHeaderTR>> res = new ResultModel<List<CrossDockHeaderTR>>();
            IActionResult actionResult = null;
            int tmpVal = 4;

            List<CrossDockHeaderTR> daataVal = new List<CrossDockHeaderTR>();
            string DateNow = DateTime.Now.ToString("yyyy-MM-dd");
            string DateNowMinus = DateTime.Now.AddDays(-60).ToString("yyyy-MM-dd");
            string url = ReportServiceDOWithValue + data.Data.SiteIdFrom + "&SiteIdTo=" + data.Data.SiteIdTo + "&StartDate=" + DateNowMinus + "+&EndDate="+ DateNow + "&LoadManifestNo="+ data .Data.LoadManifestNo+ "&rs:Format=EXCELOPENXML";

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

                                CrossDockHeaderTR dd = new CrossDockHeaderTR();
                                if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                                {

                                    dd.NoTR = worksheet.Cell("M" + tmpVal).Value.ToString();
                                    dd.ItemNo = worksheet.Cell("Q" + tmpVal).Value.ToString();
                                    dd.Description = worksheet.Cell("R" + tmpVal).Value.ToString();
                                    dd.Qty = Convert.ToDecimal(worksheet.Cell("T" + tmpVal).Value.ToString());
                                    dd.CostAmount = worksheet.Cell("V" + tmpVal).GetValue<decimal?>() ?? 0;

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
                    res.ErrorMessage ="";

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

        [HttpPost("GetCrossDockSummary")]
        public async Task<IActionResult> GetCrossDockSummary(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeader>>>();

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

        [HttpPost("GetCrossDockSummaryTotalRow")]
        public async Task<IActionResult> GetCrossDockSummaryTotalRow(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockSummaryTotalRow", data);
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

        [HttpPost("GetCrossDockData")]
        public async Task<IActionResult> GetCrossDockData(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockBR/GetCrossDockData", data);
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

        [HttpPost("GetCrossDockVendorData")]
        public async Task<IActionResult> GetCrossDockVendorData(QueryModel<CrossDockVendorData> data)
        {
            ResultModel<List<CrossDockVendor>> res = new ResultModel<List<CrossDockVendor>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockVendorData>>($"api/CrossDockBR/GetCrossDockVendorData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockVendor>>>();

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

        [HttpPost("GetCrossDockVendorTotalRow")]
        public async Task<IActionResult> GetCrossDockVendorTotalRow(QueryModel<CrossDockVendorData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockVendorData>>($"api/CrossDockBR/GetCrossDockVendorTotalRow", data);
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
        [HttpPost("GetCrossDockPriceData")]
        public async Task<IActionResult> GetCrossDockPriceData(QueryModel<CrossDockPriceData> data)
        {
            ResultModel<List<CrossDockPrice>> res = new ResultModel<List<CrossDockPrice>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockPriceData>>($"api/CrossDockBR/GetCrossDockPriceData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockPrice>>>();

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

        [HttpPost("GetCrossDockPriceTotalRow")]
        public async Task<IActionResult> GetCrossDockPriceTotalRow(QueryModel<CrossDockPriceData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockPriceData>>($"api/CrossDockBR/GetCrossDockPriceTotalRow", data);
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

        #endregion

        #region Download
        [HttpPost("CrossDockDownloadReportYear")]
        public async Task<IActionResult> CrossDockDownloadReportYear(QueryModel<reqCrossDockDownloadReportYear> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<reqCrossDockDownloadReportYear>>($"api/CrossDockBR/CrossDockDownloadReportYear", data);
                var respBody = await result.Content.ReadFromJsonAsync < ResultModel<byte[]>>();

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
        [HttpPost("CrossDockDownloadOTSReportYear")]
        public async Task<IActionResult> CrossDockDownloadOTSReportYear(QueryModel<reqCrossDockDownloadReportYear> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<reqCrossDockDownloadReportYear>>($"api/CrossDockBR/CrossDockDownloadOTSReportYear", data);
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
    }
}

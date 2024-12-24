using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.TransportTracking;
using SCFacade.Services;
using System.Data;
using System.Net;
using System.Text.Json.Serialization;
using System.Text.Json;
using static SCFacade.Controllers.CrossDockController;
using static System.Net.WebRequestMethods;

namespace SCFacade.Controllers
{
    [Route("api/TransportTrackingFACADE")]
    [Authorize]
    [ApiController]

    public class SCFacadeTransportTrackingController : Controller
    {
        private readonly HttpClient _http;
        private string ReportServiceDailyDeliveryConfirmationReport = string.Empty;


        public SCFacadeTransportTrackingController(HttpClient http, IConfiguration config)
        {
            var handler = new HttpClientHandler
            {
                UseDefaultCredentials = true,
                Credentials = new NetworkCredential(config.GetValue<string>("RequestToken:userName"), config.GetValue<string>("RequestToken:password"))

            };
            _http = new HttpClient(handler) { BaseAddress = new Uri(config.GetValue<string>("BaseUri:SCBR")) };
            ReportServiceDailyDeliveryConfirmationReport = config.GetValue<string>("BaseUri:ReportServiceDailyDeliveryConfirmationReport");


        }

        [HttpPost("GetNopolDriver")]
        public async Task<IActionResult> GetItemDetailsToko([FromHeader(Name = "Authorization")] string token, QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingBR/GetNopolDriver", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiData>>>();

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

        [HttpPost("SentAvailable")]
        public async Task<IActionResult> SentAvailable([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailData> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailData>>("api/TransportTrackingBR/SentAvailable", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }

       
        [HttpPost("SuggestExpedition")]
        public async Task<IActionResult> SuggestExpedition([FromHeader(Name = "Authorization")] string token, QueryModel<SearchExpeditionModel> data)
        {
            ResultModel<List<SuggestExpeditionModel>> res = new ResultModel<List<SuggestExpeditionModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SearchExpeditionModel>>($"api/TransportTrackingBR/SuggestExpedition", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SuggestExpeditionModel>>>();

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
        [HttpPost("SentSuggestExpeditionData")]
        public async Task<IActionResult> SentSuggestExpeditionData([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingInitialMoel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingInitialMoel>>("api/TransportTrackingBR/SentSuggestExpeditionData", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }
        [HttpPost("DailyDeliveryCekLM")]
        public async Task<IActionResult> DailyDeliveryCekLM(QueryModel<DailyDeliveryModelQuery> data)
        {
            try
            {
               

                string DateNow = DateTime.Now.ToString("yyyy-MM-dd");
                string DateNowMinus = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

                string url = ReportServiceDailyDeliveryConfirmationReport + DateNowMinus + "&EndDate=" + DateNow + "&SiteId=" + data.locationid + "&ToSiteId=" + data.Data.ToSiteId + "&StatusCode=" + data.Data.StatusCode + "&LMStatus=" + data.Data.LMStatus + "&rs:Format=EXCELOPENXML";
                var response = await _http.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsByteArrayAsync();
                    using var ms = new MemoryStream(stream);
                    using var workbook = new XLWorkbook(ms, new ClosedXML.Excel.LoadOptions { GraphicEngine = NoGraphicsEngine.Instance });
                    var worksheet = workbook.Worksheet(1);

                    int tmpVal = 8;
                    List<DailyDelivery> daataVal = new List<DailyDelivery>();

                    while (!string.IsNullOrEmpty(worksheet.Cell("A" + tmpVal).GetString()))
                    {
                        DailyDelivery dd = new DailyDelivery();
                        dd.Departure_Site_Name = worksheet.Cell("A" + tmpVal).Value.ToString();
                        dd.Transporter = worksheet.Cell("B" + tmpVal).Value.ToString();
                        dd.Vehicle_No = worksheet.Cell("C" + tmpVal).Value.ToString();
                        dd.Container_No = worksheet.Cell("D" + tmpVal).Value.ToString();
                        dd.SealNo = worksheet.Cell("E" + tmpVal).Value.ToString();
                        dd.DriverName = worksheet.Cell("F" + tmpVal).Value.ToString();
                        dd.StartLoadingDate = worksheet.Cell("G" + tmpVal).Value.ToString();
                        dd.StartLoadingTime = worksheet.Cell("H" + tmpVal).Value.ToString();
                        dd.FinishLoadingDate = worksheet.Cell("I" + tmpVal).Value.ToString();
                        dd.FinishLoadingTime = worksheet.Cell("J" + tmpVal).Value.ToString();
                        dd.StartUnloadingDate = worksheet.Cell("K" + tmpVal).Value.ToString();
                        dd.StartUnloadingTime = worksheet.Cell("L" + tmpVal).Value.ToString();
                        dd.FinishUnloadingDate = worksheet.Cell("M" + tmpVal).Value.ToString();
                        dd.FinishUnloadingTime = worksheet.Cell("N" + tmpVal).Value.ToString();
                        dd.DepartureDate = worksheet.Cell("O" + tmpVal).Value.ToString();
                        dd.DepartureTime = worksheet.Cell("P" + tmpVal).Value.ToString();
                        dd.ReturnDate = worksheet.Cell("Q" + tmpVal).Value.ToString();
                        dd.ReturnTime = worksheet.Cell("R" + tmpVal).Value.ToString();
                        dd.ArrivalDate = worksheet.Cell("S" + tmpVal).Value.ToString();
                        dd.ArrivalTime = worksheet.Cell("T" + tmpVal).Value.ToString();
                        dd.DocumentReturnDate = worksheet.Cell("U" + tmpVal).Value.ToString();
                        dd.DocumentReturnTime = worksheet.Cell("V" + tmpVal).Value.ToString();
                        dd.AuthenticationNo = worksheet.Cell("W" + tmpVal).Value.ToString();
                        dd.DestinationName = worksheet.Cell("X" + tmpVal).Value.ToString();
                        dd.DeliveryOrderNo = worksheet.Cell("Y" + tmpVal).Value.ToString();
                        dd.OrderType = worksheet.Cell("Z" + tmpVal).Value.ToString();
                        dd.OrderDate = worksheet.Cell("AA" + tmpVal).Value.ToString();
                        dd.OrderTime = worksheet.Cell("AB" + tmpVal).Value.ToString();
                        dd.RequestedShipDate = worksheet.Cell("AC" + tmpVal).Value.ToString();
                        dd.Days = worksheet.Cell("AD" + tmpVal).Value.ToString();
                        dd.Lates = worksheet.Cell("AF" + tmpVal).Value.ToString();
                        dd.LoadManifestNo = worksheet.Cell("AG" + tmpVal).Value.ToString();
                        dd.GINo = worksheet.Cell("AH" + tmpVal).Value.ToString();
                        dd.TRNo = worksheet.Cell("AI" + tmpVal).Value.ToString();
                        dd.TONo = worksheet.Cell("AJ" + tmpVal).Value.ToString();
                        dd.TINo = worksheet.Cell("AK" + tmpVal).Value.ToString();
                        dd.TIDate = worksheet.Cell("AL" + tmpVal).Value.ToString();
                        dd.LMStatus = worksheet.Cell("AM" + tmpVal).Value.ToString();
                        dd.DOStatus = worksheet.Cell("AN" + tmpVal).Value.ToString();

                        daataVal.Add(dd);
                        tmpVal++;
                    }

                    return Ok(daataVal);
                }
                else
                {
                    return BadRequest("Gagal mengambil data dari Report Service.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }




        [HttpPost("CekNopolOutbound")]
        public async Task<IActionResult> CekNopolOutbound([FromHeader(Name = "Authorization")] string token, QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingBR/CekNopolOutbound", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiData>>>();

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

        [HttpPost("GetInitialTransportTrackingService")]
        public async Task<IActionResult> GetInitialTransportTrackingService([FromHeader(Name = "Authorization")] string token, QueryModel<GetInitialTransportTracking> data)
        {
            ResultModel<List<TransportTrackingInitial>> res = new ResultModel<List<TransportTrackingInitial>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetInitialTransportTracking>>($"api/TransportTrackingBR/GetInitialTransportTrackingService", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<TransportTrackingInitial>>>();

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
        [HttpPost("SentOutboundData")]
        public async Task<IActionResult> SentOutboundData([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutbound> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>("api/TransportTrackingBR/SentOutboundData", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }

        [HttpPost("SearchExpedition")]
        public async Task<IActionResult> SearchExpedition([FromHeader(Name = "Authorization")] string token, QueryModel<GetInitialTransportTracking> data)
        {
            ResultModel<List<SearchExpeditionModel>> res = new ResultModel<List<SearchExpeditionModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetInitialTransportTracking>>($"api/TransportTrackingBR/SearchExpedition", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SearchExpeditionModel>>>();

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


        [HttpPost("SentOutboundDataSelesaiMuat")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuat([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat>>("api/TransportTrackingBR/SentOutboundDataSelesaiMuat", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }
        [HttpPost("CekNopolSelesaiMuat")]
        public async Task<IActionResult> CekNopolSelesaiMuat([FromHeader(Name = "Authorization")] string token, QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiDataSelesaiMuat>> res = new ResultModel<List<NoPolisiDataSelesaiMuat>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingBR/CekNopolSelesaiMuat", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiDataSelesaiMuat>>>();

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

        [HttpPost("SentMeninggalkanDC")]
        public async Task<IActionResult> SentMeninggalkanDC([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataPintuKeluar> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataPintuKeluar>>("api/TransportTrackingBR/SentMeninggalkanDC", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }

        [HttpPost("CekNopolMasukToko")]
        public async Task<IActionResult> CekNopolMasukToko([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutboundLM> data)
        {
            ResultModel<List<NoPolisiDataMasukToko>> res = new ResultModel<List<NoPolisiDataMasukToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundLM>>($"api/TransportTrackingBR/CekNopolMasukToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiDataMasukToko>>>();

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
        [HttpPost("SentKedatanganToko")]
        public async Task<IActionResult> SentKedatanganToko([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataToko> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>("api/TransportTrackingBR/SentKedatanganToko", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }


        [HttpPost("CekLMnya")]
        public async Task<IActionResult> CekLMnya([FromHeader(Name = "Authorization")] string token, QueryModel<CekLMToko> data)
        {
            ResultModel<List<CekLMModelnya>> res = new ResultModel<List<CekLMModelnya>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CekLMToko>>($"api/TransportTrackingBR/CekLMnya", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CekLMModelnya>>>();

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

        [HttpPost("SentProsesBongkarToko")]
        public async Task<IActionResult> SentProsesBongkarToko([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataToko> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>("api/TransportTrackingBR/SentProsesBongkarToko", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }

        [HttpPost("SentSelesaiBongkarToko")]
        public async Task<IActionResult> SentSelesaiBongkarToko([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataToko> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>("api/TransportTrackingBR/SentSelesaiBongkarToko", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }

        [HttpPost("GetHeaderPicklistTokoSummary")]
        public async Task<IActionResult> GetHeaderPicklistTokoSummary([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingBR/GetHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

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
        [HttpPost("GetDetailTrackingMobilDC")]
        public async Task<IActionResult> GetDetailTrackingMobilDC([FromHeader(Name = "Authorization")] string token, QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<DetailTrackingMobil>> res = new ResultModel<List<DetailTrackingMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingBR/GetDetailTrackingMobilDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailTrackingMobil>>>();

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
        [HttpPost("GetHeaderPicklistTokoSummaryTotalRow")]
        public async Task<IActionResult> GetHeaderPicklistTokoSummaryTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingBR/GetHeaderPicklistTokoSummaryTotalRow", data);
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

        [HttpPost("FindExpeditionData")]
        public async Task<IActionResult> FindExpeditionData([FromHeader(Name = "Authorization")] string token, QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<SearchExpeditionModel>> res = new ResultModel<List<SearchExpeditionModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingBR/FindExpeditionData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SearchExpeditionModel>>>();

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

        [HttpPost("SentInboundData")]
        public async Task<IActionResult> SentInboundData([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutbound> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>("api/TransportTrackingBR/SentInboundData", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }


        [HttpPost("SentInboundDataSelesaiBongkar")]
        public async Task<IActionResult> SentInboundDataSelesaiBongkar([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutbound> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>("api/TransportTrackingBR/SentInboundDataSelesaiBongkar", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }


        [HttpPost("SentMenungguMuatan")]
        public async Task<IActionResult> SentMenungguMuatan([FromHeader(Name = "Authorization")] string token, QueryModel<SentScanLPDC> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<SentScanLPDC>>("api/TransportTrackingBR/SentMenungguMuatan", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }

        [HttpPost("CekLMDulu")]
        public async Task<IActionResult> CekLMDulu([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutboundLM> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundLM>>($"api/TransportTrackingBR/CekLMDulu", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiData>>>();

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



       

        [HttpGet("GetDetailFotoTrackingMobilDC/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{locationid}")]
        public async Task<IActionResult> GetLogBookFile(string IdStatus, string IdHeaderLPDC, string idtracking, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingBR/GetDetailFotoTrackingMobilDC/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{locationid}");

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
        [HttpPost("CancelData")]
        public async Task<IActionResult> CancelData([FromHeader(Name = "Authorization")] string token, QueryModel<SentScanLPDCCancel> Data)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                var re = await _http.PostAsJsonAsync<QueryModel<SentScanLPDCCancel>>("api/TransportTrackingBR/CancelData", Data);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }

        [HttpPost("SentKedatanganSupplier")]
        public async Task<IActionResult> SentKedatanganSupplier([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDataSupplier> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDataSupplier>>("api/TransportTrackingBR/SentKedatanganSupplier", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }

        [HttpPost("GetDataNoPolisiSupplier")]
        public async Task<IActionResult> GetDataNoPolisiSupplier([FromHeader(Name = "Authorization")] string token, QueryModel<GetDataSupplierModel> data)
        {
            ResultModel<List<NoPolisiSupplierData>> res = new ResultModel<List<NoPolisiSupplierData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataSupplierModel>>($"api/TransportTrackingBR/GetDataNoPolisiSupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiSupplierData>>>();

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
        [HttpPost("SentInboundDataSupplier")]
        public async Task<IActionResult> SentInboundDataSupplier([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>("api/TransportTrackingBR/SentInboundDataSupplier", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }



        [HttpPost("SentInboundDataSupplierSelesaiBongkar")]
        public async Task<IActionResult> SentInboundDataSupplierSelesaiBongkar([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>("api/TransportTrackingBR/SentInboundDataSupplierSelesaiBongkar", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }

        [HttpPost("SentInboundDataSupplierMeninggalkanDC")]
        public async Task<IActionResult> SentInboundDataSupplierMeninggalkanDC([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>("api/TransportTrackingBR/SentInboundDataSupplierMeninggalkanDC", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }
        [HttpPost("GetSummarySupplierTotalRow")]
        public async Task<IActionResult> GetSummarySupplierTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingBR/GetSummarySupplierTotalRow", data);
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

        [HttpPost("GetSummarySupplier")]
        public async Task<IActionResult> GetSummarySupplier([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingBR/GetSummarySupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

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

        [HttpPost("GetDetailTrackingMobilDCSupplier")]
        public async Task<IActionResult> GetDetailTrackingMobilDCSupplier([FromHeader(Name = "Authorization")] string token, QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<NoPolisiSupplierDataModel>> res = new ResultModel<List<NoPolisiSupplierDataModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingBR/GetDetailTrackingMobilDCSupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiSupplierDataModel>>>();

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

        [HttpPost("GetAllHeaderPicklistTokoSummary")]
        public async Task<IActionResult> GetAllHeaderPicklistTokoSummary([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingBR/GetAllHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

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

        [HttpPost("GetAllHeaderPicklistTokoSummaryTotalRow")]
        public async Task<IActionResult> GetAllHeaderPicklistTokoSummaryTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingBR/GetAllHeaderPicklistTokoSummaryTotalRow", data);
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




        [HttpPost("GetAllSummaryTokoReport")]
        public async Task<IActionResult> GetAllSummaryTokoReport([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingBR/GetAllSummaryTokoReport", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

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

        [HttpPost("GetAllSummaryTokoReportTotalRow")]
        public async Task<IActionResult> GetAllSummaryTokoReportTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingBR/GetAllSummaryTokoReportTotalRow", data);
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


        [HttpPost("GetDetailTrackingToko")]
        public async Task<IActionResult> GetDetailTrackingToko([FromHeader(Name = "Authorization")] string token, QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<DetailTrackingMobil>> res = new ResultModel<List<DetailTrackingMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingBR/GetDetailTrackingToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailTrackingMobil>>>();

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



        [HttpGet("GetDetailFotoTrackingMobilToko/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{fromSideID}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilToko(string IdStatus, string IdHeaderLPDC, string idtracking, string fromSideID)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingBR/GetDetailFotoTrackingMobilToko/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{fromSideID}");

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


        [HttpGet("GetDetailFotoTrackingMobilSupplierDC/{IdStatus}/{IdHeaderSupplier}/{idtrackingSupplier}/{locationid}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilSupplierDC(string IdStatus, string IdHeaderSupplier, string idtrackingSupplier, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingBR/GetDetailFotoTrackingMobilSupplierDC/{IdStatus}/{IdHeaderSupplier}/{idtrackingSupplier}/{locationid}");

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

        [HttpPost("GetReportExpeditionDC")]
        public async Task<IActionResult> GetReportExpeditionDC([FromHeader(Name = "Authorization")] string token, QueryModel<ReportParamExpeditionDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReportParamExpeditionDC>>($"api/TransportTrackingBR/GetReportExpeditionDC", data);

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

        [HttpPost("GetReportSupplierDC")]
        public async Task<IActionResult> GetReportSupplierDC([FromHeader(Name = "Authorization")] string token, QueryModel<ReportParamExpeditionDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReportParamExpeditionDC>>($"api/TransportTrackingBR/GetReportSupplierDC", data);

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

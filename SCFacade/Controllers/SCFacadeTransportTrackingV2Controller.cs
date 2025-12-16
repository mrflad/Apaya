using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.Piditi;
using SCFacade.Models.TransportTrackingV2;
using SCFacade.Services;
using System;
using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using static SCFacade.Controllers.CrossDockController;
using static SCFacade.Services.TransportTrackingV2Service;

namespace SCFacade.Controllers
{


    [Route("api/TransportTrackingV2FACADE")]
    [Authorize]
    [ApiController]

    public class SCFacadeTransportTrackingV2Controller : Controller
    {
        private readonly HttpClient _http;
        private string ReportServiceDailyDeliveryConfirmationReportV2 = string.Empty;
        TransportTrackingV2Service _TTservices = new TransportTrackingV2Service();

        private string ReportServiceDOWithValueV2 = string.Empty;
        private string DateNYA = string.Empty;
        private readonly IConfiguration _config;
        public SCFacadeTransportTrackingV2Controller(HttpClient http, IConfiguration config)
        {
            _config = config; 

            var handler = new HttpClientHandler
            {
                UseDefaultCredentials = true,
                Credentials = new NetworkCredential(config.GetValue<string>("RequestToken:userName"), config.GetValue<string>("RequestToken:password"))
            };
            _http = new HttpClient(handler) { BaseAddress = new Uri(config.GetValue<string>("BaseUri:SCBR")) };
            ReportServiceDailyDeliveryConfirmationReportV2 = config.GetValue<string>("BaseUri:ReportServiceDailyDeliveryConfirmationReport");
            ReportServiceDOWithValueV2 = config.GetValue<string>("BaseUri:ReportServiceDOWithValue");
            DateNYA = config.GetValue<string>("BaseUri:DateTransportTrackingV2");
        }
        [HttpPost("GetTypeKendaraan")]
        public async Task<IActionResult> GetTypeKendaraan([FromHeader(Name = "Authorization")] string token, QueryModel<GetParameterFromSite> data)
        {
            ResultModel<List<AGetTypeTruckModel>> res = new ResultModel<List<AGetTypeTruckModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetParameterFromSite>>($"api/TransportTrackingV2BR/GetTypeKendaraan", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AGetTypeTruckModel>>>();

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

        [HttpPost("GetCekNoPolisiDC")]
        public async Task<IActionResult> GetCekNoPolisiDC([FromHeader(Name = "Authorization")] string token, QueryModel<NoPolisiCekModel> data)
        {
            ResultModel<List<NoPolisiCekList>> res = new ResultModel<List<NoPolisiCekList>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiCekModel>>($"api/TransportTrackingV2BR/GetCekNoPolisiDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiCekList>>>();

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
        [HttpPost("SaveSentListArrivalDC")]
        public async Task<IActionResult> SaveSentListArrivalDC([FromHeader(Name = "Authorization")] string token, QueryModel<ASentDataMasukDCParameter> File)
        {

            ResultModel<QueryModel<ASentDataMasukDCParameter>> res = new ResultModel<QueryModel<ASentDataMasukDCParameter>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ASentDataMasukDCParameter>>("api/TransportTrackingV2BR/SaveSentListArrivalDC", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ASentDataMasukDCParameter>>>();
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

        [HttpPost("GetAntrianMobil")]
        public async Task<IActionResult> GetAntrianMobil([FromHeader(Name = "Authorization")] string token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<List<GetDataAntrianMobil>> res = new ResultModel<List<GetDataAntrianMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2BR/GetAntrianMobil", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDataAntrianMobil>>>();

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

        [HttpPost("GetAntrianMobilTotalRow")]
        public async Task<IActionResult> GetAntrianMobilTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2BR/GetAntrianMobilTotalRow", data);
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



        // FACADE CONTROLLER
        // FACADE CONTROLLER
        [HttpPost("DailyDeliveryCekLMV2")]
        public async Task<IActionResult> DailyDeliveryCekLMV2(QueryModel<DailyDeliveryModelQuery> data)
        {
            try
            {
                if (data?.Data == null)
                    return BadRequest("Payload tidak valid.");

                // Validasi list NoLM dari INPUT USER
                var lmList = (data.Data.NoLM ?? new List<string>())
                             .Where(x => !string.IsNullOrWhiteSpace(x))
                             .Select(x => x.Trim())
                             .Distinct()
                             .ToList();

                if (lmList.Count == 0)
                    return BadRequest("Load Manifest (NoLM) kosong.");

                // ✅ Ambil Type dari input user
                var inputType = data.Data.Type?.Trim() ?? string.Empty;
                //const string startDate = "2025-08-19";
                //const string endDate = "2025-08-19";


                 //string startDate = DateTime.Now.ToString("yyyy-MM-dd");
                 //string endDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");


                string startDate = _config.GetValue<string>("DateTransportTrackingV2:startdate");
                string endDate = _config.GetValue<string>("DateTransportTrackingV2:startend");

                if (string.IsNullOrWhiteSpace(startDate))
                {
                    startDate = DateTime.Now.ToString("yyyy-MM-dd");
                }

                if (string.IsNullOrWhiteSpace(endDate))
                {
                    endDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                }


                // URL untuk mengambil semua data
                var url =
            $"{ReportServiceDOWithValueV2}{data.locationid}" +
            $"&SiteIdTo={Uri.EscapeDataString(data.Data.ToSiteId ?? string.Empty)}" +
             $"&StartDate={startDate}" +
                        $"&EndDate={endDate}" +
            $"&LoadManifestNo:isNull=True22" +
            $"&rs:Format=EXCELOPENXML";

                _http.Timeout = TimeSpan.FromMinutes(10);

                HttpResponseMessage response;
                try
                {
                    response = await _http.GetAsync(url);
                }
                catch (TaskCanceledException)
                {
                    // Timeout dari HttpClient -> buat entry DailyDelivery dengan Status=GAGAL dan Message=TIME OUT
                    var gagalList = lmList.Select(_ => new DailyDelivery
                    {
                        Destination_Site = string.Empty,
                        Destination_Site_Name = string.Empty,
                        No_Vehicle = string.Empty,
                        Vehicle_Type_Name = string.Empty,
                        JumlahLM = "0",
                        JumlahTR = "0",
                        Message = "TIME OUT",
                        Status = "GAGAL"
                    }).ToList();

                    return Ok(gagalList);
                }
                catch (OperationCanceledException)
                {
                    var gagalList = lmList.Select(_ => new DailyDelivery
                    {
                        Destination_Site = string.Empty,
                        Destination_Site_Name = string.Empty,
                        No_Vehicle = string.Empty,
                        Vehicle_Type_Name = string.Empty,
                        JumlahLM = "0",
                        JumlahTR = "0",
                        Message = "TIME OUT",
                        Status = "GAGAL"
                    }).ToList();

                    return Ok(gagalList);
                }
                catch (HttpRequestException hre)
                {
                    // Network / request error -> laporkan sebagai GAGAL dengan pesan exception
                    var gagalList = lmList.Select(_ => new DailyDelivery
                    {
                        Destination_Site = string.Empty,
                        Destination_Site_Name = string.Empty,
                        No_Vehicle = string.Empty,
                        Vehicle_Type_Name = string.Empty,
                        JumlahLM = "0",
                        JumlahTR = "0",
                        Message = $"ERROR: {hre.Message}",
                        Status = "GAGAL"
                    }).ToList();

                    return Ok(gagalList);
                }

                if (!response.IsSuccessStatusCode)
                {
                    return BadRequest("Gagal mengambil data dari service.");
                }

                await using var respStream = await response.Content.ReadAsStreamAsync();
                using var workbook = new XLWorkbook(respStream, new ClosedXML.Excel.LoadOptions { GraphicEngine = NoGraphicsEngine.Instance });
                var worksheet = workbook.Worksheet(1);


                var service = new TransportTrackingV2Service();
                var result = service.ProcessAndFilterDailyDelivery(worksheet, lmList, inputType);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        [HttpPost("CekNopolOutboundV2")]
        public async Task<IActionResult> CekNopolOutboundV2([FromHeader(Name = "Authorization")] string token, QueryModel<CekNopolAntrian> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<CekNopolAntrian>>("api/TransportTrackingV2BR/CekNopolOutboundV2", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();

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
        [HttpPost("SentOutboundDataProsesMuatV2")]
        public async Task<IActionResult> SentOutboundDataProsesMuatV2([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailParam>>("api/TransportTrackingV2BR/SentOutboundDataProsesMuatV2", File);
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

        [HttpPost("CekNopolLMV2")]
        public async Task<IActionResult> CekNopolLMV2([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingNoPolisiParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageCekLM> res = new ResultModel<ReturnMessageCekLM>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingNoPolisiParam>>("api/TransportTrackingV2BR/CekNopolLMV2", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageCekLM>>();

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


        [HttpPost("SentOutboundDataSelesaiMuatV2")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuatV2([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingSentSelesaiMuatParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentSelesaiMuatParam>>("api/TransportTrackingV2BR/SentOutboundDataSelesaiMuatV2", File);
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

        [HttpPost("GetNopolLM")]
        public async Task<IActionResult> GetNopolLM([FromHeader(Name = "Authorization")] string token, QueryModel<ParameterNoLM> data)
        {
            ResultModel<List<IsiNoPolLM>> res = new ResultModel<List<IsiNoPolLM>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ParameterNoLM>>($"api/TransportTrackingV2BR/GetNopolLM", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<IsiNoPolLM>>>();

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
        [HttpPost("ReconcileOutboundDataSelesaiMuatV2")]
        public async Task<IActionResult> ReconcileOutboundDataSelesaiMuatV2(
    [FromHeader(Name = "Authorization")] string token,
    QueryModel<ParameterSelesaiMuat> File)
        {
            var res = new ResultModel<ReconcileOutboundResult>();

            try
            {
                // ---------- 0) Validasi token & panggil BR untuk ambil MODEL ----------
                _http.DefaultRequestHeaders.Clear();
                if (!string.IsNullOrWhiteSpace(token))
                {
                    _http.DefaultRequestHeaders.Add(
                        "Authorization",
                        token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? token : $"Bearer {token}"
                    );
                }

                var re = await _http.PostAsJsonAsync("api/TransportTrackingV2BR/ReconcileOutboundDataSelesaiMuatV2", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<List<ReturnHasilNya>>>();

                if (!(result?.isSuccess ?? false) || result?.Data == null || !result.Data.Any())
                {
                    res.isSuccess = false;
                    res.ErrorMessage = result?.ErrorMessage ?? "Data model tidak ditemukan";
                    return Ok(res);
                }

                // ---------- 1) Siapkan daftar LM (unik) ----------
                var lmList = (File.Data.SentDataSelesaiMuatReportService.NoLM ?? new List<string>())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (lmList.Count == 0)
                    return BadRequest("Load Manifest (NoLM) kosong.");

                // ---------- 2) Kumpulkan semua SiteIdTo unik dari MODEL ----------
                var uniqueToSiteIds = result.Data
                    .Select(x => x.ToSiteId)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                // daftar kegagalan per LM (akan diisi jika ada issue saat mengambil report)
                var gagalList = new List<DailyDelivery>();

                // ---------- 3) Build worksheet gabungan ----------
                using var mergedWb = new XLWorkbook();
                var mergedWs = mergedWb.AddWorksheet("Merged");
                var writeRow = 1;
                var headerWritten = false;

                // Hardcode periode (sesuai kode kamu). Kalau nanti mau dinamis tinggal ganti dari File.
                //const string startDate = "2025-08-19";
                //const string endDate = "2025-08-19";

                 //string startDate = DateTime.Now.ToString("yyyy-MM-dd"); ;
                 //string endDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"); ;


                string startDate = _config.GetValue<string>("DateTransportTrackingV2:startdate");
                string endDate = _config.GetValue<string>("DateTransportTrackingV2:startend");

                if (string.IsNullOrWhiteSpace(startDate))
                {
                    startDate = DateTime.Now.ToString("yyyy-MM-dd");
                }

                if (string.IsNullOrWhiteSpace(endDate))
                {
                    endDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                }


                // Loop **SATU PER SATU** per LM
                foreach (var lm in lmList)
                {
                    // Build filter site (boleh multi "&SiteIdTo=" berulang, sesuai pola asli kamu)
                    var siteIdFilter = string.Concat(uniqueToSiteIds.Select(siteId => $"&SiteIdTo={Uri.EscapeDataString(siteId)}"));

                    // URL per-LM
                    var url =
                        $"{ReportServiceDOWithValueV2}{File.locationid}" +
                        siteIdFilter +
                        $"&StartDate={startDate}" +
                        $"&EndDate={endDate}" +
                        $"&LoadManifestNo={Uri.EscapeDataString(lm)}" +   // <== SATU LM SAJA
                        $"&rs:Format=EXCELOPENXML";

                    HttpResponseMessage response = null;
                    try
                    {
                        response = await _http.GetAsync(url);
                    }
                    catch (TaskCanceledException)
                    {
                        // Timeout dari HttpClient
                        gagalList.Add(new DailyDelivery
                        {
                            Destination_Site = string.Empty,
                            Destination_Site_Name = string.Empty,
                            No_Vehicle = string.Empty,
                            Vehicle_Type_Name = string.Empty,
                            JumlahLM = "0",
                            JumlahTR = "0",
                            Message = "TIME OUT",
                            Status = "GAGAL"
                        });
                        // lanjut ke LM berikutnya
                        continue;
                    }
                    catch (OperationCanceledException)
                    {
                        gagalList.Add(new DailyDelivery
                        {
                            Destination_Site = string.Empty,
                            Destination_Site_Name = string.Empty,
                            No_Vehicle = string.Empty,
                            Vehicle_Type_Name = string.Empty,
                            JumlahLM = "0",
                            JumlahTR = "0",
                            Message = "TIME OUT",
                            Status = "GAGAL"
                        });
                        continue;
                    }
                    catch (Exception ex)
                    {
                        // Kesalahan lain saat mencoba request
                        gagalList.Add(new DailyDelivery
                        {
                            Destination_Site = string.Empty,
                            Destination_Site_Name = string.Empty,
                            No_Vehicle = string.Empty,
                            Vehicle_Type_Name = string.Empty,
                            JumlahLM = "0",
                            JumlahTR = "0",
                            Message = $"ERROR: {ex.Message}",
                            Status = "GAGAL"
                        });
                        continue;
                    }

                    if (response == null || !response.IsSuccessStatusCode)
                    {
                        // Catat kegagalan, tapi lanjutkan LM lain
                        var errMsg = response == null
                            ? "Gagal ambil report (response null)"
                            : $"Gagal mengambil data dari service untuk LM: {lm} (HTTP {(int)response.StatusCode})";

                        gagalList.Add(new DailyDelivery
                        {
                            Destination_Site = string.Empty,
                            Destination_Site_Name = string.Empty,
                            No_Vehicle = string.Empty,
                            Vehicle_Type_Name = string.Empty,
                            JumlahLM = "0",
                            JumlahTR = "0",
                            Message = errMsg,
                            Status = "GAGAL"
                        });
                        continue;
                    }

                    await using var respStream = await response.Content.ReadAsStreamAsync();
                    using var wb = new XLWorkbook(respStream, new ClosedXML.Excel.LoadOptions { GraphicEngine = NoGraphicsEngine.Instance });
                    var ws = wb.Worksheet(1);

                    // Append isi worksheet sumber ke worksheet gabungan
                    AppendWorksheetIntoMerged(ws, mergedWs, ref writeRow, ref headerWritten);
                }

                // Jika ada kegagalan, kembalikan list kegagalan sebagai bagian dari response (tidak mengubah signature).
                if (gagalList.Any())
                {
                    res.isSuccess = false;
                    // serialisasikan gagalList supaya caller bisa parse sebagai model DailyDelivery
                    res.ErrorMessage = JsonSerializer.Serialize(gagalList, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                    return Ok(res);
                }

                // ---------- 4) Kirim worksheet gabungan ke SERVICE rekonsiliasi ----------
                var service = new TransportTrackingV2Service();

                // Service kamu expecting IXLWorksheet, jadi kita langsung pakai mergedWs
                var reconcileAnon = service.ProcessAndFilterDailyDeliveryWithReconcile(mergedWs, lmList, result.Data);

                // Map anonymous -> ReconcileOutboundResult
                var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var json = JsonSerializer.Serialize(reconcileAnon, jsonOptions);
                var reconcileResult = JsonSerializer.Deserialize<ReconcileOutboundResult>(json, jsonOptions);

                if (reconcileResult == null)
                    return BadRequest("Gagal memetakan hasil rekonsiliasi.");

                res.Data = reconcileResult;
                res.isSuccess = true;
                return Ok(res);
            }
            catch (Exception ex)
            {
                res.isSuccess = false;
                res.ErrorCode = "500";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }



        private static void AppendWorksheetIntoMerged(IXLWorksheet source, IXLWorksheet dest, ref int writeRow, ref bool headerWritten)
        {
            // Deteksi header (mengikuti logika service-mu)
            int headerRow = Enumerable.Range(1, 100)
                .FirstOrDefault(r => source.Cell(r, "A").GetString().Trim()
                    .Equals("Departure Site", StringComparison.OrdinalIgnoreCase));
            if (headerRow == 0) headerRow = 4;

            int startDataRow = headerRow + 1;

            // Cari last col & last row yang terpakai
            var lastCol = source.LastColumnUsed()?.ColumnNumber() ?? 0;
            if (lastCol == 0) return; // kosong

            // Cari lastDataRow: berhenti saat kolom A kosong
            int r = startDataRow;
            while (!source.Cell(r, 1).IsEmpty()) r++;
            int lastDataRow = r - 1;

            if (lastDataRow < startDataRow)
                return; // tidak ada data

            // Tulis header sekali saja
            if (!headerWritten)
            {
                var headerRange = source.Range(headerRow, 1, headerRow, lastCol);
                headerRange.CopyTo(dest.Cell(writeRow, 1));
                headerWritten = true;
                writeRow++;
            }

            // Tulis semua baris data
            var dataRange = source.Range(startDataRow, 1, lastDataRow, lastCol);
            dataRange.CopyTo(dest.Cell(writeRow, 1));
            writeRow += (lastDataRow - startDataRow + 1);
        }
        [HttpPost("SentUpdateDataAntrian")]
        public async Task<IActionResult> SentUpdateDataAntrian(QueryModel<SaveUpdateAntrianDCParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<SaveUpdateAntrianDCParam>>("api/TransportTrackingV2BR/SentUpdateDataAntrian", File);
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

        [HttpPost("GetDataModApproved")]
        public async Task<IActionResult> GetDataModApproved([FromHeader(Name = "Authorization")] string token, QueryModel<GetDataMODParam> data)
        {
            ResultModel<List<IsiDataMOD>> res = new ResultModel<List<IsiDataMOD>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataMODParam>>($"api/TransportTrackingV2BR/GetDataModApproved", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<IsiDataMOD>>>();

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

        [HttpPost("GetDetailDataModApproved")]
        public async Task<IActionResult> GetDetailDataModApproved([FromHeader(Name = "Authorization")] string token, QueryModel<GetDataMODParam> data)
        {
            ResultModel<List<IsiDetailDataMOD>> res = new ResultModel<List<IsiDetailDataMOD>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataMODParam>>($"api/TransportTrackingV2BR/GetDetailDataModApproved", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<IsiDetailDataMOD>>>();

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


        [HttpPost("UpdateApprovedMOD")]
        public async Task<IActionResult> UpdateApprovedMOD([FromHeader(Name = "Authorization")] string token, QueryModel<UpdateApprovedMODParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<UpdateApprovedMODParam>>("api/TransportTrackingV2BR/UpdateApprovedMOD", File);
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

        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        [HttpPost("DailyDeliveryCekLMMultiDropV2")]
        public async Task<IActionResult> DailyDeliveryCekLMMultiDropV2(
   QueryModel<DailyDeliveryMultiDropModelQuery> data)
        {
            try
            {
                if (data?.Data == null) return BadRequest("Payload tidak valid.");

                var lmList = (data.Data.NoLM ?? new List<string>())
                             .Where(s => !string.IsNullOrWhiteSpace(s))
                             .Select(s => s.Trim())
                             .Distinct(StringComparer.OrdinalIgnoreCase)
                             .ToList();
                if (lmList.Count == 0) return BadRequest("Load Manifest (NoLM) kosong.");

                var toSiteList = (data.Data.ToSiteId ?? new List<string>())
                                 .Where(s => !string.IsNullOrWhiteSpace(s))
                                 .Select(s => s.Trim())
                                 .ToList();
                if (toSiteList.Count == 0) return BadRequest("ToSiteId kosong.");
                if (toSiteList.Count != lmList.Count) return BadRequest("Jumlah NoLM dan ToSiteId harus sama.");

                var inputType = data.Data.Type?.Trim() ?? string.Empty;
                 //string startDate = DateTime.Now.ToString("yyyy-MM-dd");
                 //string endDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");


                string startDate = _config.GetValue<string>("DateTransportTrackingV2:startdate");
                string endDate = _config.GetValue<string>("DateTransportTrackingV2:startend");

                if (string.IsNullOrWhiteSpace(startDate))
                {
                    startDate = DateTime.Now.ToString("yyyy-MM-dd");
                }

                if (string.IsNullOrWhiteSpace(endDate))
                {
                    endDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                }


                //const string startDate = "2025-08-19";
                //const string endDate = "2025-08-19";

                _http.Timeout = TimeSpan.FromMinutes(5);

                var pairs = lmList.Zip(toSiteList, (lm, site) => (lm, site)).ToList();

                var maxParallel = Math.Max(2, Math.Min(4, Environment.ProcessorCount));
                var gate = new SemaphoreSlim(maxParallel);

                var deliveries = new ConcurrentBag<DailyDelivery>();
                var doByLm = new ConcurrentDictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
                var nopolByLm = new ConcurrentDictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

                var svc = new TransportTrackingV2Service();

                async Task ProcessOneAsync((string lm, string site) p)
                {
                    await gate.WaitAsync();
                    try
                    {
                        var url =
                            $"{ReportServiceDOWithValueV2}{data.locationid}" +
                            $"&SiteIdTo={Uri.EscapeDataString(p.site)}" +
                            $"&StartDate={startDate}" +
                            $"&EndDate={endDate}" +
                            $"&LoadManifestNo:isNull=True22" +
                            $"&rs:Format=EXCELOPENXML";

                        HttpResponseMessage resp = null;
                        try
                        {
                            resp = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                        }
                        catch (TaskCanceledException)
                        {
                            // Timeout (HttpClient timeout triggers TaskCanceledException)
                            deliveries.Add(new DailyDelivery
                            {
                                Destination_Site = "",
                                Destination_Site_Name = "",
                                No_Vehicle = "",
                                Vehicle_Type_Name = "",
                                NoLM = p.lm,
                                JumlahLM = "0",
                                JumlahTR = "0",
                                Message = "TIME OUT",
                                Status = "GAGAL"
                            });
                            return;
                        }
                        catch (OperationCanceledException)
                        {
                            // Also treat as timeout/cancellation
                            deliveries.Add(new DailyDelivery
                            {
                                Destination_Site = "",
                                Destination_Site_Name = "",
                                No_Vehicle = "",
                                Vehicle_Type_Name = "",
                                NoLM = p.lm,
                                JumlahLM = "0",
                                JumlahTR = "0",
                                Message = "TIME OUT",
                                Status = "GAGAL"
                            });
                            return;
                        }

                        if (!resp.IsSuccessStatusCode)
                        {
                            deliveries.Add(new DailyDelivery
                            {
                                Destination_Site = "",
                                Destination_Site_Name = "",
                                No_Vehicle = "",
                                Vehicle_Type_Name = "",
                                NoLM = p.lm,
                                JumlahLM = "0",
                                JumlahTR = "0",
                                Message = $"Gagal ambil report untuk ToSite {p.site}",
                                Status = "FAILED"
                            });
                            return;
                        }

                        await using var stream = await resp.Content.ReadAsStreamAsync();
                        using var wb = new XLWorkbook(stream, new ClosedXML.Excel.LoadOptions { GraphicEngine = NoGraphicsEngine.Instance });
                        var ws = wb.Worksheet(1);

                        var dd = svc.ProcessSingleLMToDailyDelivery_V3(ws, p.lm, inputType,
                                       out var doSet, out var nopolSet);

                        deliveries.Add(dd);

                        doByLm.AddOrUpdate(p.lm,
                            _ => new HashSet<string>(doSet, StringComparer.OrdinalIgnoreCase),
                            (_, ex) => { foreach (var v in doSet) ex.Add(v); return ex; });

                        nopolByLm.AddOrUpdate(p.lm,
                            _ => new HashSet<string>(nopolSet, StringComparer.OrdinalIgnoreCase),
                            (_, ex) => { foreach (var v in nopolSet) ex.Add(v); return ex; });
                    }
                    finally
                    {
                        gate.Release();
                    }
                }

                await Task.WhenAll(pairs.Select(ProcessOneAsync));

                // ✅ combine + konsolidasi dilakukan SEPENUHNYA di service
                var ordered = deliveries.OrderBy(d => d.NoLM).ToList();
                var finalList = svc.CombineDailyDeliveryMessageStatus_V2(ordered, doByLm, nopolByLm);

                return Ok(finalList);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }






        [HttpPost("GetDataKeluarDC")]
        public async Task<IActionResult> GetDataKeluarDC([FromHeader(Name = "Authorization")] string token, QueryModel<ParameterNoLM> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<ParameterNoLM>>("api/TransportTrackingV2BR/GetDataKeluarDC", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();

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

        [HttpPost("SentInsertKeluarDC")]
        public async Task<IActionResult> SentInsertKeluarDC(QueryModel<SaveUpdateAntrianDCParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<SaveUpdateAntrianDCParam>>("api/TransportTrackingV2BR/SentInsertKeluarDC", File);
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

        [HttpPost("SentOutboundDataProsesMuatMultiDropV2")]
        public async Task<IActionResult> SentOutboundDataProsesMuatMultiDropV2([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingMultiDropParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingMultiDropParam>>("api/TransportTrackingV2BR/SentOutboundDataProsesMuatMultiDropV2", File);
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
        [HttpPost("GetDataStore")]
        public async Task<IActionResult> GetDataStore([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingSentDataTokoParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentDataTokoParam>>("api/TransportTrackingV2BR/GetDataStore", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();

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

        [HttpPost("SentInsertMasukToko")]
        public async Task<IActionResult> SentInsertMasukToko(QueryModel<TransportTrackingSaveMasukTokoParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveMasukTokoParam>>("api/TransportTrackingV2BR/SentInsertMasukToko", File);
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

        [HttpPost("SentOutboundDataSelesaiMuatAwalV2")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuatAwalV2([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingSentSelesaiMuatParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentSelesaiMuatParam>>("api/TransportTrackingV2BR/SentOutboundDataSelesaiMuatAwalV2", File);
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


        [HttpPost("SentInsertSelesaiBongkarToko")]
        public async Task<IActionResult> SentInsertSelesaiBongkarToko(QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam>>("api/TransportTrackingV2BR/SentInsertSelesaiBongkarToko", File);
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

       


        [HttpPost("GetNopolInbound")]
        public async Task<IActionResult> GetNopolInbound([FromHeader(Name = "Authorization")] string token, QueryModel<SentDataProsesBongkarInbound> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<SentDataProsesBongkarInbound>>("api/TransportTrackingV2BR/GetNopolInbound", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();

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


        [HttpPost("SentInsertSelesaiBongkarInbound")]
        public async Task<IActionResult> SentInsertSelesaiBongkarInbound(QueryModel<TransportTrackingSaveSelesaiBongkarParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveSelesaiBongkarParam>>("api/TransportTrackingV2BR/SentInsertSelesaiBongkarInbound", File);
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
        [HttpPost("SentInsertKeluarDCInbound")]
        public async Task<IActionResult> SentInsertKeluarDCInbound(QueryModel<SaveInsertKeluarDCInboundParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<SaveInsertKeluarDCInboundParam>>("api/TransportTrackingV2BR/SentInsertKeluarDCInbound", File);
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


        [HttpPost("GetAntrianMobilInbound")]
        public async Task<IActionResult> GetAntrianMobilInbound([FromHeader(Name = "Authorization")] string token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<List<GetDataAntrianMobil>> res = new ResultModel<List<GetDataAntrianMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2BR/GetAntrianMobilInbound", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDataAntrianMobil>>>();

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

        [HttpPost("GetAntrianMobilInboundTotalRow")]
        public async Task<IActionResult> GetAntrianMobilInboundTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2BR/GetAntrianMobilInboundTotalRow", data);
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

        [HttpPost("GetDetailTrackingMobilDCSupplierIN")]
        public async Task<IActionResult> GetDetailTrackingMobilDCSupplierIN([FromHeader(Name = "Authorization")] string token, QueryModel<DetailTrackingMobilINModel> data)
        {
            ResultModel<List<DetailDataINModel>> res = new ResultModel<List<DetailDataINModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilINModel>>($"api/TransportTrackingV2BR/GetDetailTrackingMobilDCSupplierIN", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailDataINModel>>>();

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


        [HttpGet("GetDetailFotoTrackingMobilDCIN/{InboundId}/{locationid}")]
        public async Task<IActionResult> GetLogBookFile(string InboundId, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFileIN>> res = new ResultModel<List<TransportTrackingFileIN>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFileIN>>>($"api/TransportTrackingV2BR/GetDetailFotoTrackingMobilDCIN/{InboundId}/{locationid}");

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


        [HttpPost("GetDetailTrackingMobilDC")]
        public async Task<IActionResult> GetDetailTrackingMobilDC([FromHeader(Name = "Authorization")] string token, QueryModel<DetailTrackingMobilINModel> data)
        {
            ResultModel<List<DetailDataOUTModel>> res = new ResultModel<List<DetailDataOUTModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilINModel>>($"api/TransportTrackingV2BR/GetDetailTrackingMobilDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailDataOUTModel>>>();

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
        [HttpGet("GetDetailFotoTrackingMobilDCOUT/{OutbondId}/{locationid}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilDCOUT(string OutbondId, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFileIN>> res = new ResultModel<List<TransportTrackingFileIN>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFileIN>>>($"api/TransportTrackingV2BR/GetDetailFotoTrackingMobilDCOUT/{OutbondId}/{locationid}");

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

        [HttpPost("GetDataReportMobilDC")]
        public async Task<IActionResult> GetDataReportMobilDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetDataTrackingParam> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataTrackingParam>>($"api/TransportTrackingV2BR/GetDataReportMobilDC", data);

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

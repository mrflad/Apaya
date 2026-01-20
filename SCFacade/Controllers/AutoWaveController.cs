using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.AutoWave;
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
using DocumentFormat.OpenXml.Spreadsheet;
using System.Text.Json;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace SCFacade.Controllers
{
    [Route("api/AutoWaveFacade")]
    [Authorize]
    [ApiController]
    public class AutoWaveController : Controller
    {
        private readonly HttpClient _http;
        string Audience;
        string Issuer;
        string IssuerSigningKey;
        private string client_id = string.Empty;
        private string client_secret = string.Empty;
        private string resource = string.Empty;
        private string url = string.Empty;
        private string urlReportTROts = string.Empty;
        private string urlShipmentsSplit = string.Empty;
        private string urlCreateWave = string.Empty;
        private string urlAddToWave = string.Empty;
        private string urlWaveMaster = string.Empty;

        AutoWaveServices AutoWaveServices = new AutoWaveServices();

        public AutoWaveController(HttpClient http, IConfiguration config)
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
            urlReportTROts = config.GetValue<string>("BaseUri:ReportTROts");
            urlShipmentsSplit = config.GetValue<string>("ScaleAuth:ShipmentsSplit");
            urlCreateWave = config.GetValue<string>("ScaleAuth:CreateWave");
            urlAddToWave = config.GetValue<string>("ScaleAuth:AddToWave");
            urlWaveMaster = config.GetValue<string>("ScaleAuth:MasterWave");
        }

        #region Get

        [HttpPost("GetAutoWaveHeaderPage")]
        public async Task<IActionResult> GetAutoWaveHeaderPage(QueryModel<AutoWaveData> data)
        {
            ResultModel<List<AutoWaveHeader>> res = new ResultModel<List<AutoWaveHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveBR/GetAutoWaveHeaderPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AutoWaveHeader>>>();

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

        [HttpPost("GetAutoWaveHeaderPageTotal")]
        public async Task<IActionResult> GetAutoWaveHeaderPageTotal(QueryModel<AutoWaveData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveBR/GetAutoWaveHeaderPageTotal", data);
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

        [HttpPost("GetAutoWaveData")]
        public async Task<IActionResult> GetAutoWaveData(QueryModel<AutoWaveData> data)
        {
            ResultModel<AutoWaveData> res = new ResultModel<AutoWaveData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveBR/GetAutoWaveData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<AutoWaveData>>();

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


        [HttpPost("GetAutoWaveTROts")]
        public async Task<IActionResult> GetAutoWaveTROts(QueryModel<AutoWaveData> data)
        {
            ResultModel<AutoWaveData> res = new ResultModel<AutoWaveData>();
            IActionResult actionResult = null;
            int tmpVal = 3;

            AutoWaveData result = new();
           
            string url = urlReportTROts + data.Data.AutoWaveHeader.LocationCode + "&rs:Format=EXCELOPENXML";

            try
            {
                List<AutoWaveTransferRequestDto> dataVal = new List<AutoWaveTransferRequestDto>();

                _http.Timeout = TimeSpan.FromMinutes(5);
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

                                AutoWaveTransferRequestDto dd = new AutoWaveTransferRequestDto();

                                if (!string.IsNullOrWhiteSpace(worksheet.Cell("B" + tmpVal).Value.ToString()))
                                {
                                    dd.TransferRequestNo = worksheet.Cell("B" + tmpVal).Value.ToString();        // B
                                    dd.InternalShipNum = worksheet.Cell("C" + tmpVal).Value.ToString();           // C

                                    // Order Date
                                    DateTime.TryParse(worksheet.Cell("D" + tmpVal).Value.ToString(), out DateTime orderDate);
                                    dd.OrderDate = orderDate;                                                     // D

                                    // Order Time
                                    TimeSpan.TryParse(worksheet.Cell("E" + tmpVal).Value.ToString(), out TimeSpan orderTime);
                                    dd.OrderTime = orderTime;                                                     // E

                                    DateTime.TryParse(worksheet.Cell("F" + tmpVal).Value.ToString(), out DateTime expiredDate);
                                    dd.ExpiredDate = expiredDate;                                                  // F

                                    DateTime.TryParse(worksheet.Cell("G" + tmpVal).Value.ToString(), out DateTime requestedShipDate);
                                    dd.RequestedShipDate = requestedShipDate;                                     // G

                                    dd.TrType = worksheet.Cell("H" + tmpVal).Value.ToString();                    // H

                                    dd.FromSiteId = worksheet.Cell("I" + tmpVal).Value.ToString();                // I
                                    dd.FromSiteName = worksheet.Cell("J" + tmpVal).Value.ToString();              // J

                                    dd.ToSiteId = worksheet.Cell("K" + tmpVal).Value.ToString();                  // K
                                    dd.ShipToName = worksheet.Cell("L" + tmpVal).Value.ToString();                // L

                                    dd.CategoryName = worksheet.Cell("M" + tmpVal).Value.ToString();              // M
                                    dd.SubCategoryName = worksheet.Cell("N" + tmpVal).Value.ToString();           // N

                                    dd.FunctionName = worksheet.Cell("O" + tmpVal).Value.ToString();              // O
                                    dd.SubFunctionName = worksheet.Cell("P" + tmpVal).Value.ToString();           // P

                                    dd.MasterBrandName = worksheet.Cell("Q" + tmpVal).Value.ToString();           // Q
                                    dd.BrandName = worksheet.Cell("R" + tmpVal).Value.ToString();                 // R

                                    dd.ItemNo = worksheet.Cell("S" + tmpVal).Value.ToString();                    // S
                                    dd.Description = worksheet.Cell("T" + tmpVal).Value.ToString();               // T

                                    dd.LotTable2 = worksheet.Cell("U" + tmpVal).Value.ToString();                 // U

                                    dd.Status1 = worksheet.Cell("V" + tmpVal).Value.ToString();                   // V
                                    dd.LeadingStatus = worksheet.Cell("W" + tmpVal).Value.ToString();             // W
                                    dd.TrailingStatus = worksheet.Cell("X" + tmpVal).Value.ToString();            // X

                                    dd.RejectionNote = worksheet.Cell("Y" + tmpVal).Value.ToString();             // Y

                                    decimal.TryParse(worksheet.Cell("Z" + tmpVal).Value.ToString(), out decimal qtyBase);
                                    dd.QuantityBase = qtyBase;                                                     // Z

                                    decimal.TryParse(worksheet.Cell("AA" + tmpVal).Value.ToString(), out decimal outstandingQty);
                                    dd.OutstandingQuantityBase = outstandingQty;                                  // AA

                                    dd.Comment = worksheet.Cell("AB" + tmpVal).Value.ToString();                  // AB
                                    dd.Uom = worksheet.Cell("AC" + tmpVal).Value.ToString();                      // AC

                                    dd.Address = worksheet.Cell("AD" + tmpVal).Value.ToString();                  // AD
                                    dd.PhoneNum = worksheet.Cell("AE" + tmpVal).Value.ToString();                 // AE

                                    decimal.TryParse(worksheet.Cell("AF" + tmpVal).Value.ToString(), out decimal weight);
                                    dd.Weight = weight;                                                           // AF

                                    decimal.TryParse(worksheet.Cell("AG" + tmpVal).Value.ToString(), out decimal volume);
                                    dd.Volume = volume;                                                           // AG

                                    dd.CustomerPo = worksheet.Cell("AH" + tmpVal).Value.ToString();               // AH
                                    dd.InternalShipmentLineNum = worksheet.Cell("AI" + tmpVal).Value.ToString();  // AI
                                    dd.WaveNum = worksheet.Cell("AJ" + tmpVal).Value.ToString();                  // AJ

                                    int.TryParse(worksheet.Cell("AK" + tmpVal).Value.ToString(), out int stockWms);
                                    dd.StockWms = stockWms;                                                       // AK

                                    dd.KategoriKota = worksheet.Cell("AL" + tmpVal).Value.ToString();             // AL
                                    dd.NettGross = worksheet.Cell("AM" + tmpVal).Value.ToString();                // AM

                                    dd.ItemClassByLocation = worksheet.Cell("AN" + tmpVal).Value.ToString();      // AN
                                    dd.VendorName = worksheet.Cell("AO" + tmpVal).Value.ToString();               // AO

                                    dataVal.Add(dd);


                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        dataVal = dataVal.Where(x => x.Status1 == "In Pool" && x.OutstandingQuantityBase > 0 && x.StockWms > 0).ToList();
                    }

                    if (dataVal.Any())
                    {
                        // =====================================================
                        // 1. APPLY FILTER (ValDataTmp)
                        // =====================================================
                        List<AutoWaveTransferRequestDto> ValDataTmp;

                        if (data.Data.AutoWaveHeaderFilter != null && data.Data.AutoWaveHeaderFilter.Any())
                        {
                            IEnumerable<AutoWaveTransferRequestDto> query = dataVal;


                            List<string> trTypes = AutoWaveServices.GetFilter(data.Data.AutoWaveHeaderFilter, "TR_TYPE");
                            List<string> toSiteId = AutoWaveServices.GetFilter(data.Data.AutoWaveHeaderFilter, "TO_SITE_ID");
                            List<string> CategoryName = AutoWaveServices.GetFilter(data.Data.AutoWaveHeaderFilter, "CATEGORY_NAME");
                            List<string> itemNo = AutoWaveServices.GetFilter(data.Data.AutoWaveHeaderFilter, "ITEM_NO");


                            query = query.Where(x =>
                                    (!trTypes.Any() || trTypes.Contains(x.TrType)) &&
                                    (!toSiteId.Any() || toSiteId.Contains(x.ToSiteId)) &&
                                    (!CategoryName.Any() || CategoryName.Contains(x.CategoryName)) &&
                                    (!itemNo.Any() || itemNo.Contains(x.ItemNo))
                                );

                            ValDataTmp = query.ToList();
                        }
                        else
                        {
                            ValDataTmp = dataVal;
                        }

                        // =====================================================
                        // 2. HITUNG TR YANG MULTI ITEM (PAKAI FULL DATA)
                        // =====================================================
                        var multiItemTR = dataVal
                            .GroupBy(x => x.TransferRequestNo)
                            .Where(g => g.Select(i => i.ItemNo).Distinct().Count() > 1)
                            .Select(g => g.Key)
                            .ToHashSet();

                        // =====================================================
                        // 3. PREPARE RESULT
                        // =====================================================
                        AutoWaveHeader Header = new();
                        List<AutoWaveDetail> detailList = new();
                        List<AutoWaveDetailSplit> splitList = new();
                        List<AutoWaveHeaderFilter> FilterList = new();

                        string autoWaveHeaderId = Guid.NewGuid().ToString();

                        bool hasItemFilter = false;

                        if (data.Data.AutoWaveHeader.Type == 1 || data.Data.AutoWaveHeader.Type == 3)
                        {
                            hasItemFilter = true;
                        }

                        // =====================================================
                        // 4. PROCESS DATA
                        // =====================================================
                        foreach (var item in ValDataTmp)
                        {                     
                            string autoWaveDetailId = Guid.NewGuid().ToString();
                            bool isMultiItem = hasItemFilter && multiItemTR.Contains(item.TransferRequestNo);

                            // Add Header
                            Header = (new AutoWaveHeader
                            {
                                AutoWaveHeaderId = autoWaveHeaderId,
                                IdCode = string.Empty,
                                InternalLaunchNum = string.Empty,
                                LocationCode = data.Data.AutoWaveHeader.LocationCode,
                                LocationName = data.Data.AutoWaveHeader.LocationName,
                                Type = data.Data.AutoWaveHeader.Type,
                                WaveType = data.Data.AutoWaveHeader.WaveType,
                                IdStatus = 1,
                                AuditUserName = data.userEmail
                            });


                            // =========================
                            // AutoWaveDetail (ALWAYS)
                            // =========================
                            detailList.Add(new AutoWaveDetail
                            {
                                AutoWaveDetailId = autoWaveDetailId,
                                AutoWaveHeaderId = autoWaveHeaderId,

                                FromSiteId = item.FromSiteId,
                                FromSiteName = item.FromSiteName,
                                ToSiteId = item.ToSiteId,
                                ToSiteName = item.ShipToName,

                                TransferRequestNo = item.TransferRequestNo,
                                InternalShipNum = item.InternalShipNum,
                                InternalShipmentLineNumber = item.InternalShipmentLineNum,
                                TypeTR = item.TrType,

                                ItemNo = item.ItemNo,
                                ItemName = item.Description,
                                QtyBase = item.OutstandingQuantityBase,
                                Active = true,

                                AuditUserName = data.userEmail
                            });

                            // =========================
                            // AutoWaveDetailSplit
                            // ONLY JIKA ADA ITEM FILTER
                            // =========================
                            if (hasItemFilter)
                            {
                                splitList.Add(new AutoWaveDetailSplit
                                {
                                    AutoWaveDetailSplitId = Guid.NewGuid().ToString(),
                                    AutoWaveDetailId = autoWaveDetailId,

                                    InternalShipNumOld = item.InternalShipNum,
                                    InternalShipNumNew = isMultiItem
                                        ? "0"
                                        : item.InternalShipNum,
                                    InternalShipmentLineNumber = item.InternalShipmentLineNum,
                                    ItemNo = item.ItemNo,
                                    QtyBase = item.OutstandingQuantityBase,
                                    IdStatus = 1,

                                    AuditUserName = data.userEmail
                                });
                            }
                        }

                        data.Data.AutoWaveHeaderFilter?.ForEach(x => x.AutoWaveHeaderId = autoWaveHeaderId);



                        QueryModel<AutoWaveData> TmpVal = new();
                        TmpVal.Data = new();
                        TmpVal.Data.AutoWaveHeader = Header;
                        TmpVal.Data.AutoWaveDetail = detailList;
                        TmpVal.Data.AutoWaveDetailSplit = splitList;
                        TmpVal.Data.AutoWaveHeaderFilter = data.Data.AutoWaveHeaderFilter;

                        var resultReq = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveBR/InsertAutoWaveData", TmpVal);
                        var respBodyReq = await resultReq.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveData>>>();

                        res.Data = respBodyReq.Data.Data;
                        res.isSuccess = respBodyReq.isSuccess;
                        res.ErrorCode = respBodyReq.ErrorCode;
                        res.ErrorMessage = respBodyReq.ErrorMessage;

                        actionResult = Ok(res);

                    }
                    else
                    {
                        res.Data = result;
                        res.isSuccess = false;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "No Data InPool..!";

                        actionResult = Ok(res);
                    }
                }
                else
                {
                    actionResult = BadRequest("Connection failure reporting service..");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return actionResult;
        }

        [HttpPost("GetAutoWaveStatus")]
        public async Task<IActionResult> GetAutoWaveStatus(QueryModel<string> data)
        {
            ResultModel<List<AutoWaveStatus>> res = new ResultModel<List<AutoWaveStatus>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/AutoWaveBR/GetAutoWaveStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AutoWaveStatus>>>();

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

        [HttpPost("GetAutoWaveDownload")]
        public async Task<IActionResult> GetAutoWaveDownload(QueryModel<AutoWaveHeader> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]> ();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWaveBR/GetAutoWaveDownload", data);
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

        [HttpPost("InsertAutoWaveData")]
        public async Task<IActionResult> InsertAutoWaveData(QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new ResultModel<QueryModel<AutoWaveData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveBR/InsertAutoWaveData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveData>>>();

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

        [HttpPost("UpdateAutoWaveHeaderById")]
        public async Task<IActionResult> UpdateAutoWaveHeaderById(QueryModel<AutoWaveHeader> data)
        {
            ResultModel<QueryModel<AutoWaveHeader>> res = new ResultModel<QueryModel<AutoWaveHeader>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWaveBR/UpdateAutoWaveHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveHeader>>>();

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

        [HttpPost("UpdateAutoWaveDetailStatus")]
        public async Task<IActionResult> UpdateAutoWaveDetailStatus(QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new ResultModel<QueryModel<AutoWaveData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveBR/UpdateAutoWaveDetailStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveData>>>();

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

        [HttpPost("UpdateAutoWaveDetailSplitQty")]
        public async Task<IActionResult> UpdateAutoWaveDetailSplitQty(QueryModel<AutoWaveDetailSplit> data)
        {
            ResultModel<QueryModel<AutoWaveDetailSplit>> res = new ResultModel<QueryModel<AutoWaveDetailSplit>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveDetailSplit>>($"api/AutoWaveBR/UpdateAutoWaveDetailSplitQty", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveDetailSplit>>>();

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

        #region Scale

        [HttpPost("SentScale")]
        public async Task<IActionResult> SentScale(QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new ResultModel<QueryModel<AutoWaveData>>();
            IActionResult actionResult = null;

            try
            {
                data.Data.AutoWaveHeader.IdStatus = 6;
                QueryModel<AutoWaveHeader> Header = new();
                Header.Data = new();
                Header.Data = data.Data.AutoWaveHeader;

                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWaveBR/UpdateAutoWaveHeaderById", Header);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveHeader>>>();

                if (respBody.isSuccess == true)
                {

                    string UserEmail = data.userEmail;
                    var resultTmp = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveBR/GetAutoWaveData", data);
                    var TmpResult = await resultTmp.Content.ReadFromJsonAsync<ResultModel<AutoWaveData>>();

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            string token = AutoWaveServices.GetToken(url, client_id, client_secret, resource);

                            if (string.IsNullOrEmpty(token))
                                return;

                            var header = TmpResult.Data.AutoWaveHeader;
                            var details = TmpResult.Data.AutoWaveDetailSplit;



                            if (details != null && details.Any())
                            {
                                var splitUrl = urlShipmentsSplit.Replace("zzzzz", header.LocationCode);
                                TmpResult.Data = await AutoWaveServices.ShipmentsSplit(splitUrl, TmpResult.Data, token, UserEmail);

                                if (TmpResult.Data.AutoWaveHeader.Type == 1)
                                {
                                    if (TmpResult.Data.AutoWaveDetailSplit.All(x => x.InternalShipNumNew != "0"))
                                    {
                                        var createWaveUrl = urlCreateWave.Replace("zzzzz", header.LocationCode);
                                        TmpResult.Data = await AutoWaveServices.CreateWave(createWaveUrl, TmpResult.Data, token, UserEmail);

                                        if (TmpResult.Data.AutoWaveHeader.InternalLaunchNum != "0" && TmpResult.Data.AutoWaveHeader.IdStatus == 2)
                                        {
                                            var addToWaveUrl = urlAddToWave.Replace("zzzzz", header.LocationCode);
                                            TmpResult.Data = await AutoWaveServices.AddShipmentToWaveDetailSplit(addToWaveUrl, TmpResult.Data, token, UserEmail);
                                        }
                                        else
                                        {
                                            TmpResult.Data.AutoWaveHeader.IdStatus = 8;
                                        }
                                    }
                                    else
                                    {
                                        TmpResult.Data.AutoWaveHeader.IdStatus = 8;
                                    }
                                }

                                if (TmpResult.Data.AutoWaveHeader.Type == 3)
                                {
                                    TmpResult.Data.AutoWaveHeader.IdStatus = 8;
                                }
                            }
                            else
                            {
                                bool StatusDetailAll = TmpResult.Data.AutoWaveDetail.All(x => x.Active == false);
                                if (StatusDetailAll == false)                                
                                {
                                    var createWaveUrl = urlCreateWave.Replace("zzzzz", header.LocationCode);
                                    TmpResult.Data = await AutoWaveServices.CreateWave(createWaveUrl, TmpResult.Data, token, UserEmail);

                                    if (TmpResult.Data.AutoWaveHeader.InternalLaunchNum != "0" && TmpResult.Data.AutoWaveHeader.IdStatus == 2)
                                    {
                                        var addToWaveUrl = urlAddToWave.Replace("zzzzz", header.LocationCode);
                                        TmpResult.Data = await AutoWaveServices.AddShipmentToWaveDetail(addToWaveUrl, TmpResult.Data, token, UserEmail);
                                    }
                                    else
                                    {
                                        TmpResult.Data.AutoWaveHeader.IdStatus = 8;
                                    }
                                }
                            }

                            QueryModel<AutoWaveData> dataVal = new();
                            dataVal.Data = new();
                            dataVal.Data = TmpResult.Data;

                            await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveBR/UpdateAutoWaveData", dataVal);
                        }
                        catch (Exception ex)
                        {
                            ex.Message.ToString();
                        }
                    });
                }


                res.Data = data;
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

        [HttpPost("waveMasters")]
        public async Task<IActionResult> waveMasters(QueryModel<AutoWaveHeader> data)
        {
            ResultModel<List<AutoWaveMasterWave>> res = new ();
            IActionResult actionResult = null;

            try
            {
                string token = AutoWaveServices.GetToken(url, client_id, client_secret, resource);

                var urlTmp = urlWaveMaster.Replace("zzzzz", data.Data.LocationCode);

                if (token != string.Empty || token != null)
                {
                    res.Data = await AutoWaveServices.waveMasters(urlTmp, data.Data, token, data.userEmail);
                }


                res.Data = res.Data;
                res.isSuccess = true;
                res.ErrorCode = "00";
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


    }
}

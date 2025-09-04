using Microsoft.AspNetCore.Mvc;
using System.Data;
using SCBR.Models;
using SCBR.Models.DbModel;
using SCBR.Models.CrossDock;
using SCBR.Models.Stream;
using SCBR.Services;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel;

namespace SCBR.Controllers
{
    [Route("api/CrossDockBR")]
    [ApiController] 
    public class CrossDockController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;

        CrossDockService CrossDockService = new CrossDockService();

        public CrossDockController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PathFolder = config.GetValue<string>("File:CrossDock:UploadFilePath");
        }

        #region Insert

        [HttpPost("InsertCrossDockHeader")]
        public async Task<IActionResult> InsertCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/InsertCrossDockHeader", data);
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
            List<CrossDockTypeFile> tmpData = new List<CrossDockTypeFile>();
            IActionResult actionResult = null;

            try
            {
                foreach (CrossDockTypeFile file in data.Data.CrossDockTypeFile)
                {
                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = CrossDockService.getDateFolder() + "\\" + data.Data.CrossDockInbondDetail.FromSiteId.ToString() + "\\" + file.FileName;

                    // === Compress & Save fisik ===
                    var compressed = CrossDockService.SaveFile(
                        PathFolder,
                        file.fileContent,
                        file.FileName,
                        data.Data.CrossDockInbondDetail.FromSiteId.ToString()
                    );

                    // update file ke versi compressed
                    file.fileContent = compressed.CompressedBytes;
                    file.FileName = compressed.FileName;
                    file.Size = (int)compressed.Size;

                    tmpData.Add(file);
                }

                data.Data.CrossDockTypeFile = tmpData;

                // kirim data yg sudah compressed ke DB
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>(
                    $"api/CrossDockDA/InsertCrossDockInbondDetail", data);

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
            List<CrossDockTypeFile> tmpData = new List<CrossDockTypeFile>();
            IActionResult actionResult = null;

            try
            {
                // === Loop file, compress, update data ===
                foreach (CrossDockTypeFile file in data.Data.CrossDockTypeFile)
                {
                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = CrossDockService.getDateFolder() + "\\" + data.Data.CrossDockOutbondDetail.FromSiteId.ToString() + "\\" + file.FileName;

                    // === Compress & Save fisik ===
                    var compressed = CrossDockService.SaveFile(
                        PathFolder,
                        file.fileContent,
                        file.FileName,
                        data.Data.CrossDockOutbondDetail.FromSiteId.ToString()
                    );

                    // update file ke versi compressed
                    file.fileContent = compressed.CompressedBytes;
                    file.FileName = compressed.FileName;
                    file.Size = (int)compressed.Size;

                    tmpData.Add(file);
                }

                data.Data.CrossDockTypeFile = tmpData;

                // === Kirim data ke DB (API DA) ===
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetailData>>(
                    $"api/CrossDockDA/InsertCrossDockOutbondDetail", data);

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
            List<CrossDockTypeFile> tmpData = new List<CrossDockTypeFile>();
            IActionResult actionResult = null;

            try
            {
                QueryModel<CrossDockInbondDetail> val = new QueryModel<CrossDockInbondDetail>();
                val.Data = new CrossDockInbondDetail();
                val.Data.Id = data.Data.CrossDockHeaderTransit.CrossDockInbondDetailId;
                val.Data.FromSiteId = data.Data.CrossDockHeaderTransit.FromSiteId;
                val.Data.SourceSiteId = data.Data.CrossDockHeaderTransit.ToSiteId;

                var CheckData = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockDA/GetCrossDockTransitInboundDetail", val);
                var CheckDataVal = await CheckData.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

                if (CheckDataVal.Data == null || CheckDataVal.Data.Count() == 0 || CheckDataVal.Data.Any(x => x.IdStatus == 11) == false )
                {
                    foreach (CrossDockTypeFile file in data.Data.CrossDockTypeFile)
                    {
                        string RdnName = Path.GetRandomFileName();
                        file.FileName = RdnName + "_" + file.FileName;
                        file.FilePath = CrossDockService.getDateFolder() + "\\" + data.Data.CrossDockHeaderTransit.FromSiteId.ToString() + "\\" + file.FileName;
                        tmpData.Add(file);
                    }

                    data.Data.CrossDockTypeFile = tmpData;

                    var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderTransitData>>($"api/CrossDockDA/InsertCrossDockTransitInbondDetail", data);
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderTransitData>>>();

                    foreach (CrossDockTypeFile file in data.Data.CrossDockTypeFile)
                    {
                        CrossDockService.SaveFile(PathFolder, file.fileContent, file.FileName, data.Data.CrossDockHeaderTransit.FromSiteId.ToString());
                    }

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
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Data ini sudah tersedia...!";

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

        [HttpPost("InsertCrossDockTransitOutbondDetail")]
        public async Task<IActionResult> InsertCrossDockTransitOutbondDetail(QueryModel<CrossDockHeaderTransitData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderTransitData>> res = new ResultModel<QueryModel<CrossDockHeaderTransitData>>();
            IActionResult actionResult = null;

            try
            {
                // === Step 1: Validasi dulu ===
                var val = new QueryModel<CrossDockInbondDetail>
                {
                    Data = new CrossDockInbondDetail
                    {
                        Id = data.Data.CrossDockHeaderTransit.CrossDockInbondDetailId,
                        FromSiteId = data.Data.CrossDockHeaderTransit.FromSiteId,
                        SourceSiteId = data.Data.CrossDockHeaderTransit.ToSiteId
                    }
                };

                var checkData = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>(
                    $"api/CrossDockDA/GetCrossDockTransitOutbondDetail", val);

                var checkDataVal = await checkData.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

                if (checkDataVal.Data == null || !checkDataVal.Data.Any() || !checkDataVal.Data.Any(x => x.IdStatus == 11))
                {
                    // === Step 2: Proses file (rename, path, compress) ===
                    var tmpData = new List<CrossDockTypeFile>();

                    foreach (var file in data.Data.CrossDockTypeFile)
                    {
                        string rdnName = Path.GetRandomFileName();
                        file.FileName = rdnName + "_" + file.FileName;
                        file.FilePath = CrossDockService.getDateFolder() + "\\" +
                                        data.Data.CrossDockHeaderTransit.FromSiteId.ToString() + "\\" +
                                        file.FileName;

                        // Compress & Save
                        var compressed = CrossDockService.SaveFile(
                            PathFolder,
                            file.fileContent,
                            file.FileName,
                            data.Data.CrossDockHeaderTransit.FromSiteId.ToString()
                        );

                        file.fileContent = compressed.CompressedBytes;
                        file.FileName = compressed.FileName;
                        file.Size = (int)compressed.Size;

                        tmpData.Add(file);
                    }

                    data.Data.CrossDockTypeFile = tmpData;

                    // === Step 3: Insert ke DB via API ===
                    var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderTransitData>>(
                        $"api/CrossDockDA/InsertCrossDockTransitOutbondDetail", data);

                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderTransitData>>>();

                    res.Data = respBody.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    // === Data sudah ada ===
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Data ini sudah tersedia...!";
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

        [HttpPost("UpdateCrossDockHeader")]
        public async Task<IActionResult> UpdateCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/UpdateCrossDockHeader", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDockDA/UpdateCrossDockInbondDetail", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetailData>>($"api/CrossDockDA/UpdateCrossDockOutbondDetail", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDelivery>>($"api/CrossDockDA/UpdateCrossDockHeaderDelivery", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDelivery>>>();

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

        [HttpPost("UpdateCrossDockHeaderTransit")]
        public async Task<IActionResult> UpdateCrossDockHeaderTransit(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/UpdateCrossDockHeaderTransit", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDockDA/UpdateCrossDockHeaderDeliveryTransit", data);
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

        [HttpPost("UpdateCrossDockInbondDetailTransit")]
        public async Task<IActionResult> UpdateCrossDockInbondDetailTransit(QueryModel<CrossDockHeaderDeliveryTransit> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDockDA/UpdateCrossDockInbondDetailTransit", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDockDA/UpdateCrossDockOutbondDetailTransit", data);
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
            ResultModel<CrossDockInbondDetailData> res = new ResultModel<CrossDockInbondDetailData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDockDA/UpdateCrossDockKoliInbond", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockInbondDetailData>>();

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

        [HttpPost("UpdateCrossDockVendor")]
        public async Task<IActionResult> UpdateCrossDockVendor(QueryModel<CrossDockVendor> data)
        {
            ResultModel<CrossDockVendor> res = new ResultModel<CrossDockVendor>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockVendor>>($"api/CrossDockDA/UpdateCrossDockVendor", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockVendor>>();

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

        [HttpPost("UpdateVendorCrossDockHeader")]
        public async Task<IActionResult> UpdateVendorCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/UpdateVendorCrossDockHeader", data);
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
            ResultModel<CrossDockPrice> res = new ResultModel<CrossDockPrice>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockPrice>>($"api/CrossDockDA/UpdateCrossDockPrice", data);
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

        #endregion

        #region Get

        [HttpPost("GetCrossDockHeader")]
        public async Task<IActionResult> GetCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockHeader", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockHeaderTotalRow", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockHeaderTransit", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockHeaderTransitTotalRow", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockHeaderId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockHeader>>();

                if (respBody.Data != null)
                {
                    respBody.Data.QRCode = CrossDockService.GenerateQRCode(respBody.Data.IdCode);
                }
              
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockHeaderIdCode", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockHeaderTR", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockHeaderTracking", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockDA/GetCrossDockInbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockInbondDetail>>>();

                if (respBody.Data != null)
                {
                    foreach (var val in respBody.Data)
                    {
                        if (val.NoKoli != string.Empty)
                        {
                            val.QrCode = CrossDockService.GenerateQRCode(val.NoKoli);
                        }

                    }
                }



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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockDA/GetCrossDockInbondDetailNoKoli", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockDA/GetCrossDockInbondDetailFile", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetail>>($"api/CrossDockDA/GetCrossDockOutbondDetailFile", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeader>>($"api/CrossDockDA/GetCrossDockAllFiles", data);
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
                byte[] DataStream = CrossDockService.DownloadFile(PathFolder + data.Data.FilePath);

                data.Data.fileContent = DataStream;

                res.Data = data.Data;

                res.isSuccess =true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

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

        [HttpPost("GetCrossDockOutbondDetail")]
        public async Task<IActionResult> GetCrossDockOutbondDetail(QueryModel<CrossDockOutbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetail>>($"api/CrossDockDA/GetCrossDockOutbondDetail", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockDA/GetCrossDockOutbondDetailByCrossDockID", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockDA/GetCrossDockTransitInbondDetailByCrossDockID", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockDA/GetCrossDockTransitOutbondDetailByCrossDockID", data);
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
                var result = await _http.GetFromJsonAsync<ResultModel<List<CrossDockVendor>>>($"api/CrossDockDA/GetCrossDockVendor");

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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockPrice", data);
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

        [HttpPost("GetCrossDockSummary")]
        public async Task<IActionResult> GetCrossDockSummary(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockSummary", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockSummaryTotalRow", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockDA/GetCrossDockData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockDownloadData>>>();


                if (respBody.isSuccess)
                {
                    res.Data = CrossDockService.ExportDataCrossDock(respBody.Data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockVendorData>>($"api/CrossDockDA/GetCrossDockVendorData", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockVendorData>>($"api/CrossDockDA/GetCrossDockVendorTotalRow", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockPriceData>>($"api/CrossDockDA/GetCrossDockPriceData", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockPriceData>>($"api/CrossDockDA/GetCrossDockPriceTotalRow", data);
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
            byte[] bait = new byte[0];
            IActionResult actionResult = null;
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<reqCrossDockDownloadReportYear>>($"api/CrossDockDA/CrossDockDownloadReportYear", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<respCrossDockDownloadReportYear>>>();
                bait = CrossDockService.DownloadYear(respBody.Data) ;

                if (respBody.isSuccess)
                {
                    res.Data = bait;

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
            byte[] bait = new byte[0];
            IActionResult actionResult = null;
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<reqCrossDockDownloadReportYear>>($"api/CrossDockDA/CrossDockDownloadOTSReportYear", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<respCrossDockDownloadReportYear>>>();
                bait = CrossDockService.DownloadYear(respBody.Data);

                if (respBody.isSuccess)
                {
                    res.Data = bait;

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

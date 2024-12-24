using ICSharpCode.SharpZipLib.Core;
using Microsoft.AspNetCore.Mvc;
using SCBR.Models;
using SCBR.Models.DbModel;
using SCBR.Models.TransportTracking;
using SCBR.Services;
using System.Data;
using System.Text.Json;

namespace SCBR.Controllers
{
    [Route("api/TransportTrackingBR")]
    [ApiController]

    public class SCTransportTrackingController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        TransportTrackingBRService TransportTrackingBRService = new TransportTrackingBRService();

        public SCTransportTrackingController(HttpClient http, IConfiguration config)
        {

            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PathFolder = config.GetValue<string>("File:TransportTracking:UploadFilePath");
        }

        [HttpPost("GetNopolDriver")]
        public async Task<IActionResult> GetNopolDriver(QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingDA/GetNopolDriver", data);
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

        //[HttpPost("SentAvailable")]
        //public async Task<IActionResult> SentAvailable(QueryModel<SentAvailableLPDC> File)
        //{
        //    IActionResult actionResult = null;
        //    ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        //    try
        //    {
        //        var result = await _http.PostAsJsonAsync<QueryModel<SentAvailableLPDC>>($"api/TransportTrackingDA/SentAvailable", File);

        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;

        //        actionResult = Ok(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = res.isSuccess;
        //        res.ErrorCode = res.ErrorCode;
        //        res.ErrorMessage = res.ErrorMessage;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}

        [HttpPost("SentAvailable")]
        public async Task<IActionResult> SentAvailable(QueryModel<TransportTrackingDetailData> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "Pintu_Masuk_DC" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailData>>($"api/TransportTrackingDA/SentAvailable", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "Pintu_Masuk_DC");
                }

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



       

        [HttpPost("SuggestExpedition")]
        public async Task<IActionResult> SuggestExpedition(QueryModel<SearchExpeditionModel> data)
        {
            ResultModel<List<SuggestExpeditionModel>> res = new ResultModel<List<SuggestExpeditionModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SearchExpeditionModel>>($"api/TransportTrackingDA/SuggestExpedition", data);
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
        public async Task<IActionResult> SentSuggestExpeditionData(QueryModel<TransportTrackingInitialMoel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingInitialMoel>>($"api/TransportTrackingDA/SentSuggestExpeditionData", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }

        [HttpPost("CekNopolOutbound")]
        public async Task<IActionResult> CekNopolOutbound(QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingDA/CekNopolOutbound", data);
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
        public async Task<IActionResult> GetInitialTransportTrackingService(QueryModel<GetInitialTransportTracking> data)
        {
            ResultModel<List<TransportTrackingInitial>> res = new ResultModel<List<TransportTrackingInitial>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetInitialTransportTracking>>($"api/TransportTrackingDA/GetInitialTransportTrackingService", data);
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
        public async Task<IActionResult> SentOutboundData(QueryModel<TransportTrackingDetailDataOutbound> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                string DateNow = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + $"Proses_Muat_{DateNow}" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>($"api/TransportTrackingDA/SentOutboundData", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, $"Proses_Muat_{DateNow}");
                }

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


        [HttpPost("SearchExpedition")]
        public async Task<IActionResult> SearchExpedition(QueryModel<GetInitialTransportTracking> data)
        {
            ResultModel<List<SearchExpeditionModel>> res = new ResultModel<List<SearchExpeditionModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetInitialTransportTracking>>($"api/TransportTrackingDA/SearchExpedition", data);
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
        public async Task<IActionResult> SentOutboundDataSelesaiMuat(QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "Selesai_Muat" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat>>($"api/TransportTrackingDA/SentOutboundDataSelesaiMuat", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "Selesai_Muat");
                }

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
        [HttpPost("CekNopolSelesaiMuat")]
        public async Task<IActionResult> CekNopolSelesaiMuat(QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiDataSelesaiMuat>> res = new ResultModel<List<NoPolisiDataSelesaiMuat>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingDA/CekNopolSelesaiMuat", data);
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
        public async Task<IActionResult> SentMeninggalkanDC(QueryModel<TransportTrackingDetailDataPintuKeluar> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "Pos_Keluar_DC" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataPintuKeluar>>($"api/TransportTrackingDA/SentMeninggalkanDC", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "Pos_Keluar_DC");
                }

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

        [HttpPost("CekNopolMasukToko")]
        public async Task<IActionResult> CekNopolMasukToko(QueryModel<TransportTrackingDetailDataOutboundLM> data)
        {
            ResultModel<List<NoPolisiDataMasukToko>> res = new ResultModel<List<NoPolisiDataMasukToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundLM>>($"api/TransportTrackingDA/CekNopolMasukToko", data);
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
        public async Task<IActionResult> SentKedatanganToko(QueryModel<TransportTrackingDetailDataToko> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "KedatanganToko" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>($"api/TransportTrackingDA/SentKedatanganToko", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "KedatanganToko");
                }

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


        [HttpPost("CekLMnya")]
        public async Task<IActionResult> CekLMnya(QueryModel<CekLMToko> data)
        {
            ResultModel<List<CekLMModelnya>> res = new ResultModel<List<CekLMModelnya>>();
            IActionResult actionResult = null;

            try
            {
                // Menggunakan data dari parameter QueryModel<CekLMToko> untuk pengecekan keseimbangan
                bool isBalanced = TransportTrackingBRService.CalculateBalance(ConvertToDataTable(data));

                // Asumsikan respBody.Data dihasilkan dari logika bisnis Anda atau sumber lain
                res.Data = new List<CekLMModelnya>(); // Misalnya, Anda bisa mengganti ini dengan hasil logika bisnis Anda

                foreach (var item in res.Data)
                {
                    item.IsValid = isBalanced;
                }

                res.isSuccess = isBalanced; // Atur berdasarkan logika bisnis Anda
                res.ErrorCode = "00"; // Kode sukses
                res.ErrorMessage = "Sukses"; // Pesan sukses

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



        private DataTable ConvertToDataTable(QueryModel<CekLMToko> data)
        {
            DataTable dataTable = new DataTable();

            // Menambahkan kolom ke DataTable berdasarkan model yang diberikan
            dataTable.Columns.Add("NoLMLP", typeof(string));
            dataTable.Columns.Add("NoLMModelnya", typeof(string));

            // Mengisi data ke DataTable dari satu objek `data.Data`
            var item = data.Data; // Mengakses objek CekLMToko
            dataTable.Rows.Add(item.NoLMLP, item.NoLMModelnya);

            return dataTable;
        }


        [HttpPost("SentProsesBongkarToko")]
        public async Task<IActionResult> SentProsesBongkarToko(QueryModel<TransportTrackingDetailDataToko> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "Proses_Bongkar" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>($"api/TransportTrackingDA/SentProsesBongkarToko", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "Proses_Bongkar");
                }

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

        [HttpPost("SentSelesaiBongkarToko")]
        public async Task<IActionResult> SentSelesaiBongkarToko(QueryModel<TransportTrackingDetailDataToko> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "SelesaiBongkarToko" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>($"api/TransportTrackingDA/SentSelesaiBongkarToko", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "SelesaiBongkarToko");
                }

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

        [HttpPost("GetHeaderPicklistTokoSummary")]
        public async Task<IActionResult> GetHeaderPicklistTokoSummary(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingDA/GetHeaderPicklistTokoSummary", data);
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
        public async Task<IActionResult> GetDetailTrackingMobilDC(QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<DetailTrackingMobil>> res = new ResultModel<List<DetailTrackingMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingDA/GetDetailTrackingMobilDC", data);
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
        public async Task<IActionResult> GetHeaderPicklistTokoSummaryTotalRow(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingDA/GetHeaderPicklistTokoSummaryTotalRow", data);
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
        public async Task<IActionResult> FindExpeditionData(QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<SearchExpeditionModel>> res = new ResultModel<List<SearchExpeditionModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingDA/FindExpeditionData", data);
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
        public async Task<IActionResult> SentInboundData(QueryModel<TransportTrackingDetailDataOutbound> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "ProsesBongkarDC" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>($"api/TransportTrackingDA/SentInboundData", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "ProsesBongkarDC");
                }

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


        [HttpPost("SentInboundDataSelesaiBongkar")]
        public async Task<IActionResult> SentInboundDataSelesaiBongkar(QueryModel<TransportTrackingDetailDataOutbound> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "SelesaiBongkarInbound" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>($"api/TransportTrackingDA/SentInboundDataSelesaiBongkar", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "SelesaiBongkarInbound");
                }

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

        [HttpPost("SentMenungguMuatan")]
        public async Task<IActionResult> SentMenungguMuatan(QueryModel<SentScanLPDC> data)
        {
            ResultModel<List<ReturnMessageInsertDC>> res = new ResultModel<List<ReturnMessageInsertDC>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SentScanLPDC>>($"api/TransportTrackingDA/SentMenungguMuatan", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReturnMessageInsertDC>>>();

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
        [HttpPost("CekLMDulu")]
        public async Task<IActionResult> CekLMDulu(QueryModel<TransportTrackingDetailDataOutboundLM> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundLM>>($"api/TransportTrackingDA/CekLMDulu", data);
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

        //[HttpPost("GetDetailFotoTrackingMobilDC")]
        //public async Task<IActionResult> GetDetailFotoTrackingMobilDC(QueryModel<DetailFileTransportTrackingModel> data)
        //{
        //    ResultModel<byte[]> res = new ResultModel<byte[]>();
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        var result = await _http.PostAsJsonAsync<QueryModel<DetailFileTransportTrackingModel>>($"api/TransportTrackingDA/GetDetailFotoTrackingMobilDC", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<TransportTrackingFile>>();


        //        if (respBody.Data != null)
        //        {
        //            byte[] DataStream = TransportTrackingBRService.DownloadFile(PathFolder + respBody.Data.FilePath);

        //            respBody.Data.fileContent = DataStream;

        //            if (respBody.isSuccess)
        //            {
        //                res.Data = DataStream;
        //                res.isSuccess = respBody.isSuccess;
        //                res.ErrorCode = respBody.ErrorCode;
        //                res.ErrorMessage = respBody.ErrorMessage;

        //                actionResult = Ok(res);
        //            }
        //            else
        //            {
        //                res.Data = null;

        //                res.isSuccess = respBody.isSuccess;
        //                res.ErrorCode = respBody.ErrorCode;
        //                res.ErrorMessage = respBody.ErrorMessage;

        //                actionResult = Ok(res);
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }
        //    return actionResult;

        //}



        [HttpGet("GetDetailFotoTrackingMobilDC/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{locationid}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilDC(string IdStatus, string IdHeaderLPDC, string idtracking, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingDA/GetDetailFotoTrackingMobilDC/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{locationid}");

                if (result.Data != null && result.Data.Any())
                {
                    foreach (var file in result.Data)
                    {
                        if (!string.IsNullOrEmpty(file.FilePath))
                        {
                            byte[] DataStream = TransportTrackingBRService.DownloadFile(PathFolder + file.FilePath);
                            file.fileContent = DataStream;
                        }
                        else
                        {
                            res.isSuccess = false;
                            res.ErrorMessage = "File path is missing for one of the files.";
                            return BadRequest(res);
                        }
                    }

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
                    res.ErrorMessage = "No data returned from DA Controller.";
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
        public async Task<IActionResult> CancelData(QueryModel<SentScanLPDCCancel> Data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SentScanLPDCCancel>>($"api/TransportTrackingDA/CancelData", Data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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

        [HttpPost("SentKedatanganSupplier")]
        public async Task<IActionResult> SentKedatanganSupplier(QueryModel<TransportTrackingDataSupplier> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "Pintu_Masuk_DC" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDataSupplier>>($"api/TransportTrackingDA/SentKedatanganSupplier", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "Pintu_Masuk_DC");
                }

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
        [HttpPost("GetDataNoPolisiSupplier")]
        public async Task<IActionResult> GetDataNoPolisiSupplier(QueryModel<GetDataSupplierModel> data)
        {
            ResultModel<List<NoPolisiSupplierData>> res = new ResultModel<List<NoPolisiSupplierData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataSupplierModel>>($"api/TransportTrackingDA/GetDataNoPolisiSupplier", data);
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
        public async Task<IActionResult> SentInboundDataSupplier(QueryModel<TransportTrackingDetailDataInboundSupplier> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "ProsesBongkarDCSupplier" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>($"api/TransportTrackingDA/SentInboundDataSupplier", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "ProsesBongkarDCSupplier");
                }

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


        [HttpPost("SentInboundDataSupplierSelesaiBongkar")]
        public async Task<IActionResult> SentInboundDataSupplierSelesaiBongkar(QueryModel<TransportTrackingDetailDataInboundSupplier> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "SelesaiBongkarDCSupplier" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>($"api/TransportTrackingDA/SentInboundDataSupplierSelesaiBongkar", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "SelesaiBongkarDCSupplier");
                }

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

        [HttpPost("SentInboundDataSupplierMeninggalkanDC")]
        public async Task<IActionResult> SentInboundDataSupplierMeninggalkanDC(QueryModel<TransportTrackingDetailDataInboundSupplier> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFile> tmpData = new List<TransportTrackingTypeFile>();
            IActionResult actionResult = null;

            try
            {
                if (data.Data.TransportTrackingTypeFiles == null || !data.Data.TransportTrackingTypeFiles.Any())
                {
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "TransportTrackingTypeFiles cannot be null or empty.";
                    return BadRequest(res);
                }

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    if (file.fileContent == null || file.fileContent.Length == 0)
                    {
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "File content cannot be null or empty.";
                        return BadRequest(res);
                    }

                    string RdnName = Path.GetRandomFileName();
                    file.FileName = RdnName + "_" + file.FileName;
                    file.FilePath = TransportTrackingBRService.getDateFolder() + "\\" + "MeninggalkanDCSupplier" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>($"api/TransportTrackingDA/SentInboundDataSupplierMeninggalkanDC", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFile file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingBRService.SaveFile(PathFolder, file.fileContent, file.FileName, "MeninggalkanDCSupplier");
                }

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
        [HttpPost("GetSummarySupplier")]
        public async Task<IActionResult> GetSummarySupplier(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingDA/GetSummarySupplier", data);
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
        [HttpPost("GetSummarySupplierTotalRow")]
        public async Task<IActionResult> GetSummarySupplierTotalRow(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingDA/GetSummarySupplierTotalRow", data);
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
        [HttpPost("GetDetailTrackingMobilDCSupplier")]
        public async Task<IActionResult> GetDetailTrackingMobilDCSupplier(QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<NoPolisiSupplierDataModel>> res = new ResultModel<List<NoPolisiSupplierDataModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingDA/GetDetailTrackingMobilDCSupplier", data);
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
        public async Task<IActionResult> GetAllHeaderPicklistTokoSummary(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingDA/GetAllHeaderPicklistTokoSummary", data);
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
        public async Task<IActionResult> GetAllHeaderPicklistTokoSummaryTotalRow(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingDA/GetAllHeaderPicklistTokoSummaryTotalRow", data);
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
        public async Task<IActionResult> GetAllSummaryTokoReport(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingDA/GetAllSummaryTokoReport", data);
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
        public async Task<IActionResult> GetAllSummaryTokoReportTotalRow(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingDA/GetAllSummaryTokoReportTotalRow", data);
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
        public async Task<IActionResult> GetDetailTrackingToko(QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<DetailTrackingMobil>> res = new ResultModel<List<DetailTrackingMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingDA/GetDetailTrackingToko", data);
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
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingDA/GetDetailFotoTrackingMobilToko/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{fromSideID}");

                if (result.Data != null && result.Data.Any())
                {
                    foreach (var file in result.Data)
                    {
                        if (!string.IsNullOrEmpty(file.FilePath))
                        {
                            byte[] DataStream = TransportTrackingBRService.DownloadFile(PathFolder + file.FilePath);
                            file.fileContent = DataStream;
                        }
                        else
                        {
                            res.isSuccess = false;
                            res.ErrorMessage = "File path is missing for one of the files.";
                            return BadRequest(res);
                        }
                    }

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
                    res.ErrorMessage = "No data returned from DA Controller.";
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
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingDA/GetDetailFotoTrackingMobilSupplierDC/{IdStatus}/{IdHeaderSupplier}/{idtrackingSupplier}/{locationid}");

                if (result.Data != null && result.Data.Any())
                {
                    foreach (var file in result.Data)
                    {
                        if (!string.IsNullOrEmpty(file.FilePath))
                        {
                            byte[] DataStream = TransportTrackingBRService.DownloadFile(PathFolder + file.FilePath);
                            file.fileContent = DataStream;
                        }
                        else
                        {
                            res.isSuccess = false;
                            res.ErrorMessage = "File path is missing for one of the files.";
                            return BadRequest(res);
                        }
                    }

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
                    res.ErrorMessage = "No data returned from DA Controller.";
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
        public async Task<IActionResult> GetReportExpeditionDC(QueryModel<ReportParamExpeditionDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReportParamExpeditionDC>>($"api/TransportTrackingDA/GetReportExpeditionDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ExpeditionReportDC>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await TransportTrackingBRService.ExportReportExpedition(ConvertToDataTableExpeditionReportDC(respBody.Data));
                    res.Data = DataStream;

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


        private DataTable ConvertToDataTableExpeditionReportDC(List<ExpeditionReportDC> data)
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("TransporterName", typeof(string));
            dataTable.Columns.Add("Plat_Nomor", typeof(string));
            dataTable.Columns.Add("Type", typeof(string));
            dataTable.Columns.Add("Jenis_Kendaraan", typeof(string));
            dataTable.Columns.Add("ToSideId", typeof(string));
            dataTable.Columns.Add("Nama_Status", typeof(string));
            dataTable.Columns.Add("AuditDateTime", typeof(string));


            // Mengisi data ke DataTable
            foreach (var item in data)
            {
                dataTable.Rows.Add(
                item.TransporterName,
                item.Plat_Nomor,
                item.Type,
                item.Jenis_Kendaraan,
                item.ToSideId,
                item.Nama_Status,
                item.AuditDateTime);
            }

            return dataTable;
        }


        [HttpPost("GetReportSupplierDC")]
        public async Task<IActionResult> GetReportSupplierDC(QueryModel<ReportParamExpeditionDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReportParamExpeditionDC>>($"api/TransportTrackingDA/GetReportSupplierDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SupplierReportDC>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await TransportTrackingBRService.ExportReportSupplier(ConvertToDataTableSupplierReportDC(respBody.Data));
                    res.Data = DataStream;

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

        private DataTable ConvertToDataTableSupplierReportDC(List<SupplierReportDC> data)
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("Plat_Nomor", typeof(string));
            dataTable.Columns.Add("NamaSupplier", typeof(string));
            dataTable.Columns.Add("AuditDateTime", typeof(string));
           
            foreach (var item in data)
            {
                dataTable.Rows.Add(
                item.Plat_Nomor,
                item.NamaSupplier,
                item.AuditDateTime);
            }

            return dataTable;
        }

    }
}

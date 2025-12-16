using DocumentFormat.OpenXml.Bibliography;
using ICSharpCode.SharpZipLib.Core;
using Microsoft.AspNetCore.Mvc;
using SCBR.Models;
using SCBR.Models.DbModel;
using SCBR.Models.Piditi;
using SCBR.Models.TransportTrackingV2;
using SCBR.Services;
using System.Data;

namespace SCBR.Controllers
{
   

        [Route("api/TransportTrackingV2BR")]
        [ApiController]

        public class SCTransportTrackingV2Controller : Controller
        {
            private readonly HttpClient _http;
            private string PathFolderV2;
            TransportTrackingV2BRService TransportTrackingV2BRService = new TransportTrackingV2BRService();
            private string PathFolder;
            private readonly string _pathFolderV2; // root folder foto
        private int _Days = 0;
        public SCTransportTrackingV2Controller(HttpClient http, IConfiguration config)
            {

                _http = http;
                _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
                PathFolderV2 = config.GetValue<string>("File:TransportTrackingV2:UploadFilePath");
                _pathFolderV2 = config.GetValue<string>("File:TransportTrackingV2:UploadFilePath")
                            ?? throw new ArgumentNullException("File:TransportTrackingV2:UploadFilePath belum diset");
            _Days = config.GetValue<int>("tanggalreport:daysreportingtanggal");


        }

        [HttpPost("GetTypeKendaraan")]
            public async Task<IActionResult> SearchExpedition(QueryModel<GetParameterFromSite> data)
            {
                ResultModel<List<AGetTypeTruckModel>> res = new ResultModel<List<AGetTypeTruckModel>>();
                IActionResult actionResult = null;

                try
                {
                    var result = await _http.PostAsJsonAsync<QueryModel<GetParameterFromSite>>($"api/TransportTrackingV2DA/GetTypeKendaraan", data);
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
        public async Task<IActionResult> GetCekNoPolisiDC(QueryModel<NoPolisiCekModel> data)
        {
            ResultModel<List<NoPolisiCekList>> res = new ResultModel<List<NoPolisiCekList>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiCekModel>>($"api/TransportTrackingV2DA/GetCekNoPolisiDC", data);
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
        public async Task<IActionResult> SaveSentListArrivalDC(QueryModel<ASentDataMasukDCParameter> File)
        {
            ResultModel<QueryModel<ASentDataMasukDCParameter>> res = new ResultModel<QueryModel<ASentDataMasukDCParameter>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ASentDataMasukDCParameter>>($"api/TransportTrackingV2DA/SaveSentListArrivalDC", File);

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
        public async Task<IActionResult> GetAntrianMobil(QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<List<GetDataAntrianMobil>> res = new ResultModel<List<GetDataAntrianMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2DA/GetAntrianMobil", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDataAntrianMobil>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    

                    foreach (var item in respBody.Data)
                    {
                        item.days = _Days;
                    }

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
        public async Task<IActionResult> GetAntrianMobilTotalRow(QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2DA/GetAntrianMobilTotalRow", data);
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

        [HttpPost("CekNopolOutboundV2")]
        public async Task<IActionResult> CekNopolOutboundV2(QueryModel<CekNopolAntrian> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CekNopolAntrian>>($"api/TransportTrackingV2DA/CekNopolOutboundV2", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();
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


        [HttpPost("SentOutboundDataProsesMuatV2")]
        public async Task<IActionResult> SentOutboundDataProsesMuatV2(QueryModel<TransportTrackingDetailParam> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFileDC> tmpData = new List<TransportTrackingTypeFileDC>();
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

                foreach (TransportTrackingTypeFileDC file in data.Data.TransportTrackingTypeFiles)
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
                    file.FilePath = TransportTrackingV2BRService.getDateFolder() + "\\" + "ProsesMuat" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailParam>>($"api/TransportTrackingV2DA/SentOutboundDataProsesMuatV2", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFileDC file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingV2BRService.SaveFile(PathFolderV2, file.fileContent, file.FileName, "Selesai_Muat");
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


        [HttpPost("CekNopolLMV2")]
        public async Task<IActionResult> CekNopolLMV2(QueryModel<TransportTrackingNoPolisiParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageCekLM> res = new ResultModel<ReturnMessageCekLM>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingNoPolisiParam>>($"api/TransportTrackingV2DA/CekNopolLMV2", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageCekLM>>();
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


        [HttpPost("SentOutboundDataSelesaiMuatV2")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuatV2(QueryModel<TransportTrackingSentSelesaiMuatParam> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFileDC> tmpData = new List<TransportTrackingTypeFileDC>();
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

                foreach (TransportTrackingTypeFileDC file in data.Data.TransportTrackingTypeFiles)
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
                    file.FilePath = TransportTrackingV2BRService.getDateFolder() + "\\" + "Selesai_Muat" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentSelesaiMuatParam>>($"api/TransportTrackingV2DA/SentOutboundDataSelesaiMuatV2", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFileDC file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingV2BRService.SaveFile(PathFolderV2, file.fileContent, file.FileName, "Selesai_Muat");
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
        [HttpPost("GetNopolLM")]
        public async Task<IActionResult> GetNopolLM(QueryModel<ParameterNoLM> data)
        {
            ResultModel<List<IsiNoPolLM>> res = new ResultModel<List<IsiNoPolLM>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ParameterNoLM>>($"api/TransportTrackingV2DA/GetNopolLM", data);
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
        public async Task<IActionResult> ReconcileOutboundDataSelesaiMuatV2(QueryModel<ParameterSelesaiMuat> File)
        {
            IActionResult actionResult = null;
            ResultModel<List<ReturnHasilNya>> res = new ResultModel<List<ReturnHasilNya>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ParameterSelesaiMuat>>($"api/TransportTrackingV2DA/ReconcileOutboundDataSelesaiMuatV2", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReturnHasilNya>>>();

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
                res.ErrorCode = "500";
                res.ErrorMessage = ex.Message;
                actionResult = BadRequest(res);
            }
            return actionResult;
        }
        [HttpPost("SentUpdateDataAntrian")]
        public async Task<IActionResult> SentUpdateDataAntrian(QueryModel<SaveUpdateAntrianDCParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SaveUpdateAntrianDCParam>>($"api/TransportTrackingV2DA/SentUpdateDataAntrian", File);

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


        [HttpPost("GetDataModApproved")]
        public async Task<IActionResult> GetDataModApproved(QueryModel<GetDataMODParam> data)
        {
            ResultModel<List<IsiDataMOD>> res = new ResultModel<List<IsiDataMOD>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataMODParam>>($"api/TransportTrackingV2DA/GetDataModApproved", data);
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
        public async Task<IActionResult> GetDetailDataModApproved(QueryModel<GetDataMODParam> data)
        {
            ResultModel<List<IsiDetailDataMOD>> res = new ResultModel<List<IsiDetailDataMOD>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataMODParam>>($"api/TransportTrackingV2DA/GetDetailDataModApproved", data);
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
        public async Task<IActionResult> UpdateApprovedMOD(QueryModel<UpdateApprovedMODParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<UpdateApprovedMODParam>>($"api/TransportTrackingV2DA/UpdateApprovedMOD", File);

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
        [HttpPost("GetDataKeluarDC")]
        public async Task<IActionResult> GetDataKeluarDC(QueryModel<ParameterNoLM> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ParameterNoLM>>($"api/TransportTrackingV2DA/GetDataKeluarDC", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();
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

        [HttpPost("SentInsertKeluarDC")]
        public async Task<IActionResult> SentInsertKeluarDC(QueryModel<SaveUpdateAntrianDCParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SaveUpdateAntrianDCParam>>($"api/TransportTrackingV2DA/SentInsertKeluarDC", File);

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

        [HttpPost("SentOutboundDataProsesMuatMultiDropV2")]
        public async Task<IActionResult> SentOutboundDataProsesMuatMultiDropV2(QueryModel<TransportTrackingMultiDropParam> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFileDC> tmpData = new List<TransportTrackingTypeFileDC>();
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

                foreach (TransportTrackingTypeFileDC file in data.Data.TransportTrackingTypeFiles)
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
                    file.FilePath = TransportTrackingV2BRService.getDateFolder() + "\\" + "ProsesMuat" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingMultiDropParam>>($"api/TransportTrackingV2DA/SentOutboundDataProsesMuatMultiDropV2", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFileDC file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingV2BRService.SaveFile(PathFolderV2, file.fileContent, file.FileName, "Selesai_Muat");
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
        [HttpPost("GetDataStore")]
        public async Task<IActionResult> GetDataStore(QueryModel<TransportTrackingSentDataTokoParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentDataTokoParam>>($"api/TransportTrackingV2DA/GetDataStore", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();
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


        [HttpPost("SentInsertMasukToko")]
        public async Task<IActionResult> SentInsertMasukToko(QueryModel<TransportTrackingSaveMasukTokoParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveMasukTokoParam>>($"api/TransportTrackingV2DA/SentInsertMasukToko", File);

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

        [HttpPost("SentOutboundDataSelesaiMuatAwalV2")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuatAwalV2(QueryModel<TransportTrackingSentSelesaiMuatParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentSelesaiMuatParam>>($"api/TransportTrackingV2DA/SentOutboundDataSelesaiMuatAwalV2", File);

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
        [HttpPost("SentInsertSelesaiBongkarToko")]
        public async Task<IActionResult> SentInsertSelesaiBongkarToko(QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFileDC> tmpData = new List<TransportTrackingTypeFileDC>();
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

                foreach (TransportTrackingTypeFileDC file in data.Data.TransportTrackingTypeFiles)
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
                    file.FilePath = TransportTrackingV2BRService.getDateFolder() + "\\" + "KedatanganToko" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam>>($"api/TransportTrackingV2DA/SentInsertSelesaiBongkarToko", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFileDC file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingV2BRService.SaveFile(PathFolderV2, file.fileContent, file.FileName, "SelesaiBongkar");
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
        [HttpPost("GetNopolInbound")]
        public async Task<IActionResult> GetNopolInbound(QueryModel<SentDataProsesBongkarInbound> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SentDataProsesBongkarInbound>>($"api/TransportTrackingV2DA/GetNopolInbound", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();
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
        [HttpPost("SentInsertSelesaiBongkarInbound")]
        public async Task<IActionResult> SentInsertSelesaiBongkarInbound(QueryModel<TransportTrackingSaveSelesaiBongkarParam> data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            List<TransportTrackingTypeFileDC> tmpData = new List<TransportTrackingTypeFileDC>();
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

                foreach (TransportTrackingTypeFileDC file in data.Data.TransportTrackingTypeFiles)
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
                    file.FilePath = TransportTrackingV2BRService.getDateFolder() + "\\" + "SelesaiBongkarInbound" + "\\" + file.FileName;
                    tmpData.Add(file);
                }

                data.Data.TransportTrackingTypeFiles = tmpData;

                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveSelesaiBongkarParam>>($"api/TransportTrackingV2DA/SentInsertSelesaiBongkarInbound", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                foreach (TransportTrackingTypeFileDC file in data.Data.TransportTrackingTypeFiles)
                {
                    TransportTrackingV2BRService.SaveFile(PathFolderV2, file.fileContent, file.FileName, "SelesaiBongkarInbound");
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

        [HttpPost("SentInsertKeluarDCInbound")]
        public async Task<IActionResult> SentInsertKeluarDCInbound(QueryModel<SaveInsertKeluarDCInboundParam> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SaveInsertKeluarDCInboundParam>>($"api/TransportTrackingV2DA/SentInsertKeluarDCInbound", File);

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


        [HttpPost("GetAntrianMobilInbound")]
        public async Task<IActionResult> GetAntrianMobilInbound(QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<List<GetDataAntrianMobil>> res = new ResultModel<List<GetDataAntrianMobil>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2DA/GetAntrianMobilInbound", data);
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
        public async Task<IActionResult> GetAntrianMobilInboundTotalRow(QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2DA/GetAntrianMobilInboundTotalRow", data);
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
        public async Task<IActionResult> GetDetailTrackingMobilDCSupplierIN(QueryModel<DetailTrackingMobilINModel> data)
        {
            ResultModel<List<DetailDataINModel>> res = new ResultModel<List<DetailDataINModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilINModel>>($"api/TransportTrackingV2DA/GetDetailTrackingMobilDCSupplierIN", data);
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
        public async Task<IActionResult> GetDetailFotoTrackingMobilDC(string InboundId, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFileIN>> res = new ResultModel<List<TransportTrackingFileIN>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFileIN>>>($"api/TransportTrackingV2DA/GetDetailFotoTrackingMobilDCIN/{InboundId}/{locationid}");

                if (result.Data != null && result.Data.Any())
                {
                    foreach (var file in result.Data)
                    {
                        if (!string.IsNullOrEmpty(file.FilePath))
                        {
                            byte[] DataStream = TransportTrackingV2BRService.DownloadFile(PathFolderV2 + file.FilePath);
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

        [HttpPost("GetDetailTrackingMobilDC")]
        public async Task<IActionResult> GetDetailTrackingMobilDC(QueryModel<DetailTrackingMobilINModel> data)
        {
            ResultModel<List<DetailDataOUTModel>> res = new ResultModel<List<DetailDataOUTModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilINModel>>($"api/TransportTrackingV2DA/GetDetailTrackingMobilDC", data);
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
        public async Task<IActionResult> GetDetailFotoTrackingMobilDCOUT(string OutbondId, int locationid)
        {
            var res = new ResultModel<List<TransportTrackingFileIN>>();
            IActionResult actionResult;

            try
            {
                // Panggil DA Controller
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFileIN>>>(
                    $"api/TransportTrackingV2DA/GetDetailFotoTrackingMobilDCOUT/{OutbondId}/{locationid}");

                if (result?.Data != null && result.Data.Any())
                {
                    foreach (var file in result.Data)
                    {
                        if (!string.IsNullOrWhiteSpace(file.FilePath))
                        {
                            // Bangun full path: root (dari appsettings) + relative path (dari DB)
                            var fullPath = TransportTrackingV2BRService.BuildFullPath(_pathFolderV2, file.FilePath);

                            // Opsional: debug/log path-nya biar kelihatan
                            System.Diagnostics.Debug.WriteLine($"[DEBUG] FullPath Foto: {fullPath}");

                            if (!System.IO.File.Exists(fullPath))
                            {
                                res.isSuccess = false;
                                res.ErrorCode = "03";
                                res.ErrorMessage = $"File tidak ditemukan: {fullPath}";
                                return BadRequest(res);
                            }

                            // Baca file jadi byte[]
                            byte[] dataStream = TransportTrackingV2BRService.DownloadFile(fullPath);
                            file.fileContent = dataStream;
                        }
                        else
                        {
                            res.isSuccess = false;
                            res.ErrorCode = "02";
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
                    res.isSuccess = result?.isSuccess ?? false;
                    res.ErrorCode = result?.ErrorCode ?? "01";
                    res.ErrorMessage = "No data returned from DA Controller.";
                    actionResult = Ok(res);
                }
            }
            catch (FileNotFoundException fnfEx)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "04";
                res.ErrorMessage = fnfEx.Message;
                actionResult = BadRequest(res);
            }
            catch (Exception ex)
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
        public async Task<IActionResult> GetDatCheckerDC(QueryModel<GetDataTrackingParam> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataTrackingParam>>($"api/TransportTrackingV2DA/GetDataReportMobilDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ListDataReport>>>();

                if (respBody.isSuccess)
                {
                    // Optimized data conversion and writing process
                    byte[] DataStream = await TransportTrackingV2BRService.GetProsesReportTracking(ConvertToDataTableDataListReportTracking(respBody.Data));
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

        // Convert List to DataTable
        private DataTable ConvertToDataTableDataListReportTracking(List<ListDataReport> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("SiteId", typeof(string));
            dataTable.Columns.Add("SiteName", typeof(string));
            dataTable.Columns.Add("Type", typeof(string));
            dataTable.Columns.Add("Jenis", typeof(string));
            dataTable.Columns.Add("Nopol", typeof(string));
            dataTable.Columns.Add("DriverName", typeof(string));
            dataTable.Columns.Add("Expedisi", typeof(string));
            dataTable.Columns.Add("RTG", typeof(string));
            dataTable.Columns.Add("SafetyChecklist", typeof(string));
            dataTable.Columns.Add("Checker", typeof(string));
            dataTable.Columns.Add("Operator", typeof(string));
            dataTable.Columns.Add("Note", typeof(string));
            dataTable.Columns.Add("NoLM", typeof(string));
            dataTable.Columns.Add("JumlahTR", typeof(string));
            dataTable.Columns.Add("QtyLD", typeof(string));
            dataTable.Columns.Add("JumlahPalet", typeof(string));
            dataTable.Columns.Add("JumlahKoli", typeof(string));
            dataTable.Columns.Add("JumlahBoxKoli", typeof(string));
            dataTable.Columns.Add("StatusName", typeof(string));


            foreach (var item in data)
            {
                dataTable.Rows.Add(item.SiteId, item.SiteName, item.Type, item.Jenis, 
                    item.Nopol, item.DriverName, item.Expedisi, item.RTG, item.SafetyChecklist, 
                    item.Checker, item.Operator, item.Note, item.NoLM, item.JumlahTR, item.QtyLD,
                    item.JumlahPalet, item.JumlahKoli, item.JumlahBoxKoli, item.StatusName);
            }

            return dataTable;
        }
    }
}

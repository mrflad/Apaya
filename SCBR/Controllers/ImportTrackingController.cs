using Microsoft.AspNetCore.Mvc;
using System.Data;
using SCBR.Models;
using SCBR.Models.DbModel;
using SCBR.Models.ImportTracking;
using SCBR.Models.Stream;
using SCBR.Services;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel;

namespace SCBR.Controllers
{
    [Route("api/ImportTrackingBR")]
    [ApiController]
    public class ImportTrackingController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private int _Days = 0;

        ImportTrackingService ImportTrackingService = new ImportTrackingService();

        public ImportTrackingController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PathFolder = config.GetValue<string>("File:ImportTracking:UploadFilePath");
            _Days = config.GetValue<int>("tahunreport:daysreportingtahun");
        }

        #region Insert

        [HttpPost("InsertImportHeader")]
        public async Task<IActionResult> InsertImportHeader(QueryModel<ImportDataV2> data)
        {
            ResultModel<QueryModel<ImportDataV2>> res = new ResultModel<QueryModel<ImportDataV2>>();
            IActionResult actionResult = null;

            try
            {

                string RdnName = Path.GetRandomFileName();
                data.Data.ImportFile.FileName = RdnName + "_" + data.Data.ImportFile.FileName;
                data.Data.ImportFile.FilePath = ImportTrackingService.getDateFolder() + "\\" + data.Data.ImportFile.FileName;

                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingDA/InsertImportHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataV2>>>();

                ImportTrackingService.SaveFile(PathFolder, data.Data.ImportFile.fileContent, data.Data.ImportFile.FileName);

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

        [HttpPost("InsertImportPIHeader")]
        public async Task<IActionResult> InsertImportPIHeader(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                string RdnName = Path.GetRandomFileName();
                data.Data.ImportPIHeaderFile.FileName = RdnName + "_" + data.Data.ImportPIHeaderFile.FileName;
                data.Data.ImportPIHeaderFile.FilePath = ImportTrackingService.getDateFolder() + "\\" + data.Data.ImportPIHeaderFile.FileName;

                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/InsertImportPIHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDataV2>>>();

                ImportTrackingService.SaveFile(PathFolder, data.Data.ImportPIHeaderFile.fileContent, data.Data.ImportPIHeaderFile.FileName);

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

        [HttpPost("InsertImportPIHeaderNew")]
        public async Task<IActionResult> InsertImportPIHeaderNew(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                string RdnName = Path.GetRandomFileName();
                data.Data.ImportSuggestFile.FileName = RdnName + "_" + data.Data.ImportSuggestFile.FileName;
                data.Data.ImportSuggestFile.FilePath = ImportTrackingService.getDateFolder() + "\\" + data.Data.ImportSuggestFile.FileName;


                foreach (var tmpFile in data.Data.ImportAnalisaFile)
                {
                    string RdnName2 = Path.GetRandomFileName();
                    tmpFile.FileName = RdnName2 + "_" + tmpFile.FileName;
                    tmpFile.FilePath = ImportTrackingService.getDateFolder() + "\\" + tmpFile.FileName;
                }

                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/InsertImportPIHeaderNew", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDataV2>>>();

                ImportTrackingService.SaveFile(PathFolder, data.Data.ImportSuggestFile.fileContent, data.Data.ImportSuggestFile.FileName);

                foreach (var tmpFile in data.Data.ImportAnalisaFile)
                {
                    ImportTrackingService.SaveFile(PathFolder, tmpFile.fileContent, tmpFile.FileName);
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

        [HttpPost("InsertImportPODetail")]
        public async Task<IActionResult> InsertImportPODetail(QueryModel<ImportPODataV2> data)
        {
            ResultModel<QueryModel<ImportPODataV2>> res = new ResultModel<QueryModel<ImportPODataV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODataV2>>($"api/ImportTrackingDA/InsertImportPODetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPODataV2>>>();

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

        [HttpPost("InsertImportPIHeaderETA")]
        public async Task<IActionResult> InsertImportPIHeaderETA(QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderETDV2>> res = new ResultModel<QueryModel<ImportPIHeaderETDV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingDA/InsertImportPIHeaderETA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderETDV2>>>();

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

        [HttpPost("InsertImportPIHeaderETD")]
        public async Task<IActionResult> InsertImportPIHeaderETD(QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderETDV2>> res = new ResultModel<QueryModel<ImportPIHeaderETDV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingDA/InsertImportPIHeaderETD", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderETDV2>>>();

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

        [HttpPost("InsertImportPIDetail")]
        public async Task<IActionResult> InsertImportPIDetail(QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingDA/InsertImportPIDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDetailV2>>>();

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

        [HttpPost("InsertImportAnalisa")]
        public async Task<IActionResult> InsertImportAnalisa(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                foreach (var tmpFile in data.Data.ImportAnalisaFile)
                {
                    string RdnName2 = Path.GetRandomFileName();
                    tmpFile.FileName = RdnName2 + "_" + tmpFile.FileName;
                    tmpFile.FilePath = ImportTrackingService.getDateFolder() + "\\" + tmpFile.FileName;
                }

                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/InsertImportAnalisa", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDataV2>>>();


                foreach (var tmpFile in data.Data.ImportAnalisaFile)
                {
                    ImportTrackingService.SaveFile(PathFolder, tmpFile.fileContent, tmpFile.FileName);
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

        #endregion

        #region Get

        [HttpPost("GetImportHeader")]
        public async Task<IActionResult> GetImportHeader(QueryModel<ImportDataV2> data)
        {
            ResultModel<List<ImportDataV2>> res = new ResultModel<List<ImportDataV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingDA/GetImportHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportDataV2>>>();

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

        [HttpPost("GetImportHeaderTotalRow")]
        public async Task<IActionResult> GetImportHeaderTotalRow(QueryModel<ImportDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingDA/GetImportHeaderTotalRow", data);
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

        [HttpPost("GetImportHeaderById")]
        public async Task<IActionResult> GetImportHeaderById(QueryModel<ImportHeaderV2> data)
        {
            ResultModel<ImportHeaderV2> res = new ResultModel<ImportHeaderV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderV2>>($"api/ImportTrackingDA/GetImportHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportHeaderV2>>();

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

        [HttpPost("GetImportHeaderByIdCode")]
        public async Task<IActionResult> GetImportHeaderByIdCode(QueryModel<ImportHeaderV2> data)
        {
            ResultModel<ImportHeaderV2> res = new ResultModel<ImportHeaderV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderV2>>($"api/ImportTrackingDA/GetImportHeaderByIdCode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportHeaderV2>>();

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

        [HttpPost("GetImportHeaderTracking")]
        public async Task<IActionResult> GetImportHeaderTracking(QueryModel<ImportDataV2> data)
        {
            ResultModel<List<ImportTrackingV2>> res = new ResultModel<List<ImportTrackingV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingDA/GetImportHeaderTracking", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportTrackingV2>>>();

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

        [HttpPost("GetImportDetail")]
        public async Task<IActionResult> GetImportDetail(QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingDA/GetImportDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportDataV2>>();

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

        [HttpPost("GetImportDetailByIdCode")]
        public async Task<IActionResult> GetImportDetailByIdCode(QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingDA/GetImportDetailByIdCode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportDataV2>>();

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

        [HttpPost("GetImportHeaderFile")]
        public async Task<IActionResult> GetImportHeaderFile(QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();
            IActionResult actionResult = null;

            try
            {
                byte[] DataStream = ImportTrackingService.DownloadFile(PathFolder + data.Data.ImportFile.FilePath);
                data.Data.ImportFile.fileContent = DataStream;

                res.Data = data.Data;
                res.isSuccess = true;
                res.ErrorCode = string.Empty;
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

        [HttpPost("GetImportPIContainer")]
        public async Task<IActionResult> GetImportPIContainer(QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<ImportPIContainerV2> res = new ResultModel<ImportPIContainerV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTrackingDA/GetImportPIContainer", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIContainerV2>>();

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

        [HttpPost("GetImportPIDetail")]
        public async Task<IActionResult> GetImportPIDetail(QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<List<ImportPIDetailV2>> res = new ResultModel<List<ImportPIDetailV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingDA/GetImportPIDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIDetailV2>>>();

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

        [HttpPost("GetImportPIHeader")]
        public async Task<IActionResult> GetImportPIHeader(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIDataV2>> res = new ResultModel<List<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/GetImportPIHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIDataV2>>>();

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

        [HttpPost("GetImportPIHeaderTotalRow")]
        public async Task<IActionResult> GetImportPIHeaderTotalRow(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/GetImportPIHeaderTotalRow", data);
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

        [HttpPost("GetImportPIHeaderById")]
        public async Task<IActionResult> GetImportPIHeaderById(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<ImportPIDataV2> res = new ResultModel<ImportPIDataV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingDA/GetImportPIHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIDataV2>>();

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

        [HttpPost("GetImportPIHeaderFile")]
        public async Task<IActionResult> GetImportPIHeaderFile(QueryModel<ImportPIHeaderFileV2> data)
        {
            ResultModel<ImportPIHeaderFileV2> res = new ResultModel<ImportPIHeaderFileV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderFileV2>>($"api/ImportTrackingDA/GetImportPIHeaderFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIHeaderFileV2>>();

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

        [HttpPost("GetImportPIHeaderTracking")]
        public async Task<IActionResult> GetImportPIHeaderTracking(QueryModel<ImportPIHeaderTrackingV2> data)
        {
            ResultModel<List<ImportPIHeaderTrackingV2>> res = new ResultModel<List<ImportPIHeaderTrackingV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderTrackingV2>>($"api/ImportTrackingDA/GetImportPIHeaderTracking", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIHeaderTrackingV2>>>();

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

        [HttpPost("GetImportPIRemarks")]
        public async Task<IActionResult> GetImportPIRemarks(QueryModel<ImportPIRemarksV2> data)
        {
            ResultModel<ImportPIRemarksV2> res = new ResultModel<ImportPIRemarksV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIRemarksV2>>($"api/ImportTrackingDA/GetImportPIRemarks", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIRemarksV2>>();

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

        [HttpPost("GetImportPISellerBank")]
        public async Task<IActionResult> GetImportPISellerBank(QueryModel<ImportPISellerBankV2> data)
        {
            ResultModel<ImportPISellerBankV2> res = new ResultModel<ImportPISellerBankV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPISellerBankV2>>($"api/ImportTrackingDA/GetImportPISellerBank", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPISellerBankV2>>();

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

        [HttpGet("GetImportMasterCurrency")]
        public async Task<IActionResult> GetImportMasterCurrency()
        {
            ResultModel<List<ImportMasterCurrencyV2>> res = new ResultModel<List<ImportMasterCurrencyV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterCurrencyV2>>>($"api/ImportTrackingDA/GetImportMasterCurrency");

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

        [HttpGet("GetImportMasterStatus")]
        public async Task<IActionResult> GetImportMasterStatus()
        {
            ResultModel<List<ImportMasterStatusV2>> res = new ResultModel<List<ImportMasterStatusV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterStatusV2>>>($"api/ImportTrackingDA/GetImportMasterStatus");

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

        [HttpPost("GetImportMasterCost")]
        public async Task<IActionResult> GetImportMasterCost(QueryModel<MasterCostV2> data)
        {
            ResultModel<List<MasterCostV2>> res = new ResultModel<List<MasterCostV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<MasterCostV2>>($"api/ImportTrackingDA/GetImportMasterCost", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<MasterCostV2>>>();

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

        [HttpPost("GetImportPOHeaderByIdPI")]
        public async Task<IActionResult> GetImportPOHeaderByIdPI(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<List<ImportPOHeaderV2>> res = new ResultModel<List<ImportPOHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingDA/GetImportPOHeaderByIdPI", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPOHeaderV2>>>();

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

        [HttpPost("GetImportPOHeaderById")]
        public async Task<IActionResult> GetImportPOHeaderById(QueryModel<ImportPOHeaderV2> data)
        {
            ResultModel<ImportPODataV2> res = new ResultModel<ImportPODataV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOHeaderV2>>($"api/ImportTrackingDA/GetImportPOHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPODataV2>>();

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

        [HttpPost("GetImportPIHeaderETA")]
        public async Task<IActionResult> GetImportPIHeaderETA(QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<List<ImportPIHeaderETDV2>> res = new ResultModel<List<ImportPIHeaderETDV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingDA/GetImportPIHeaderETA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIHeaderETDV2>>>();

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

        [HttpPost("GetImportPIHeaderETD")]
        public async Task<IActionResult> GetImportPIHeaderETD(QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<List<ImportPIHeaderETDV2>> res = new ResultModel<List<ImportPIHeaderETDV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingDA/GetImportPIHeaderETD", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIHeaderETDV2>>>();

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

        [HttpGet("GetImportPOOutstanding")]
        public async Task<IActionResult> GetImportPOOutstanding()
        {
            ResultModel<PurchaseHeaderRoot> res = new ResultModel<PurchaseHeaderRoot>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<PurchaseHeaderRoot>>($"api/ImportTrackingDA/GetImportPOOutstanding");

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

        [HttpPost("GetImportPOReceiving")]
        public async Task<IActionResult> GetImportPOReceiving(QueryModel<ImportPOReceivingV2> data)
        {
            ResultModel<List<ImportPOReceivingV2>> res = new ResultModel<List<ImportPOReceivingV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOReceivingV2>>($"api/ImportTrackingDA/GetImportPOReceiving", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPOReceivingV2>>>();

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

        [HttpPost("QuotationNonCeramic")]
        public async Task<IActionResult> QuotationNonCeramic(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<ImportPIDataV2> res = new ResultModel<ImportPIDataV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingDA/GetImportPIHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIDataV2>>();

                //byte[] DataStream = await ImportTrackingService.QuotationNonCeramic(respBody.Data, _http);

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

        [HttpGet("GetImportPIExport")]
        public async Task<IActionResult> GetImportPIExport()
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportPIExportV2>>>($"api/ImportTrackingDA/GetImportPIExport");

                byte[] DataStream = await ImportTrackingService.ImportPIExport(result.Data);

                if (result.isSuccess)
                {
                    res.Data = DataStream;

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

        [HttpGet("GetImportMasterDestination")]
        public async Task<IActionResult> GetImportMasterDestination()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingDA/GetImportMasterDestination");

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

        [HttpGet("GetImportMasterIncoTerm")]
        public async Task<IActionResult> GetImportMasterIncoTerm()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingDA/GetImportMasterIncoTerm");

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

        [HttpGet("GetImportMasterLoading")]
        public async Task<IActionResult> GetImportMasterLoading()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingDA/GetImportMasterLoading");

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

        [HttpGet("GetImportMasterTOP")]
        public async Task<IActionResult> GetImportMasterTOP()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingDA/GetImportMasterTOP");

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

        [HttpGet("GetImportMasterEBSCIC")]
        public async Task<IActionResult> GetImportMasterEBSCIC()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingDA/GetImportMasterEBSCIC");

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

        [HttpPost("GetImportSuggestFile")]
        public async Task<IActionResult> GetImportSuggestFile(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                byte[] DataStream = ImportTrackingService.DownloadFile(PathFolder + data.Data.ImportSuggestFile.FilePath);
                res.Data = DataStream;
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

        [HttpPost("GetImportAnalisaFile")]
        public async Task<IActionResult> GetImportAnalisaFile(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                byte[] DataStream = ImportTrackingService.DownloadFile(PathFolder + data.Data.ImportAnalisaFile.FirstOrDefault().FilePath);
                res.Data = DataStream;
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

        [HttpPost("GetImportPIFile")]
        public async Task<IActionResult> GetImportPIFile(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                byte[] DataStream = ImportTrackingService.DownloadFile(PathFolder + data.Data.ImportPIHeaderFile.FilePath);
                res.Data = DataStream;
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

        [HttpGet("GetImportPIExportCost")]
        public async Task<IActionResult> GetImportPIExportCost()
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportPIExportCostV2>>>($"api/ImportTrackingDA/GetImportPIExportCost");

                byte[] DataStream = await ImportTrackingService.ImportPIExportCost(result.Data);

                if (result.isSuccess)
                {
                    res.Data = DataStream;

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

        [HttpGet("GetImportPIExportOutstanding")]
        public async Task<IActionResult> GetImportPIExportOutstanding()
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportPIExportOutstandingV2>>>($"api/ImportTrackingDA/GetImportPIExportOutstanding");

                byte[] DataStream = await ImportTrackingService.ImportPIExportOutstanding(result.Data);

                if (result.isSuccess)
                {
                    res.Data = DataStream;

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

        [HttpPost("GetImportPOCost")]
        public async Task<IActionResult> GetImportPOCost(QueryModel<ImportPOCost_2_V2> data)
        {
            ResultModel<List<ImportPOCost_2_V2>> res = new ResultModel<List<ImportPOCost_2_V2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOCost_2_V2>>($"api/ImportTrackingDA/GetImportPOCost", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPOCost_2_V2>>>();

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

        [HttpPost("GetImportProgress")]
        public async Task<IActionResult> GetImportProgress(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIExportV2>> res = new ResultModel<List<ImportPIExportV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/GetImportProgress", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIExportV2>>>();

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

        [HttpPost("GetImportProgressTotalRow")]
        public async Task<IActionResult> GetImportProgressTotalRow(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/GetImportProgressTotalRow", data);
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

        ////////////////////////// NEW /////////////////////////////////////
        
        [HttpPost("GetImportPIHeaderIdStatusTotalRow")]
        public async Task<IActionResult> GetImportPIHeaderIdStatusTotalRow(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/GetImportPIHeaderIdStatusTotalRow", data);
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


        [HttpPost("GetImportPIHeaderIdStatus")]
        public async Task<IActionResult> GetImportPIHeaderIdStatus(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIDataV2>> res = new ResultModel<List<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/GetImportPIHeaderIdStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIDataV2>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    foreach (var item in respBody.Data)
                    {
                        item.ImportHeader.days = _Days;
                    }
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


        [HttpGet("GetYear")]
        public async Task<IActionResult> GetYear()
        {
            ResultModel<List<Year>> res = new ResultModel<List<Year>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<Year>>>($"api/ImportTrackingDA/GetYear");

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


        [HttpPost("GetImportPIExportDownload")]
        public async Task<IActionResult> GetImportPIExportDownload(QueryModel<ImportPIDataDownloadV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync($"api/ImportTrackingDA/GetImportPIExportDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIDataDownloadV2>>>();

                if (respBody.isSuccess && respBody.Data != null && respBody.Data.Any())
                {
                    byte[] DataStream = await ImportTrackingService.GetDataImportProgress(
                        ConvertToDataTableDataImportProgress(respBody.Data)
                    );

                    res.Data = DataStream;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false; // ⬅ sesuai permintaan
                    res.ErrorCode = respBody?.ErrorCode;
                    res.ErrorMessage = respBody?.ErrorMessage;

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

        private DataTable ConvertToDataTableDataImportProgress(List<ImportPIDataDownloadV2> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("IdCode", typeof(string));
            dataTable.Columns.Add("SiteName", typeof(string));
            dataTable.Columns.Add("VendorName", typeof(string));
            dataTable.Columns.Add("PlanETA", typeof(string));
            dataTable.Columns.Add("IdStatus", typeof(string));
            dataTable.Columns.Add("StatusName", typeof(string));
            dataTable.Columns.Add("InvoiceNumber", typeof(string));
            dataTable.Columns.Add("InvoiceDate", typeof(string));
            dataTable.Columns.Add("Incoterm", typeof(string));
            dataTable.Columns.Add("SizeContainer", typeof(string));
            dataTable.Columns.Add("TotalContainer", typeof(string));
            dataTable.Columns.Add("ContainerType", typeof(string));
            dataTable.Columns.Add("EBSCIC", typeof(string));
            dataTable.Columns.Add("DeliveryTime", typeof(string));
            dataTable.Columns.Add("TermOfPayment", typeof(string));
            dataTable.Columns.Add("PortOfLoading", typeof(string));
            dataTable.Columns.Add("Destination", typeof(string));
            dataTable.Columns.Add("IdItem", typeof(string));
            dataTable.Columns.Add("ItemName", typeof(string));
            dataTable.Columns.Add("UnitPrice", typeof(string));
            dataTable.Columns.Add("ETD", typeof(string));
            dataTable.Columns.Add("ETA", typeof(string));
            dataTable.Columns.Add("DP", typeof(string));
            dataTable.Columns.Add("Payment", typeof(string));
            dataTable.Columns.Add("StartDate", typeof(string));
            dataTable.Columns.Add("LastDate", typeof(string));
            dataTable.Columns.Add("TotalDays", typeof(string));
            dataTable.Columns.Add("CategoryName", typeof(string));

            foreach (var item in data)
            {
                // Pastikan ImportPIHeaderDownloadDetail tidak null dan ada isinya
                if (item?.ImportPIHeaderDownloadDetail == null || !item.ImportPIHeaderDownloadDetail.Any())
                    continue;

                foreach (var d in item.ImportPIHeaderDownloadDetail)
                {
                    if (d == null) continue; // skip jika objek detail null

                    dataTable.Rows.Add(
                        d.Id,
                        d.IdCode,
                        d.SiteName,
                        d.VendorName,
                        d.PlanETA,
                        d.IdStatus,
                        d.StatusName,
                        d.InvoiceNumber,
                        d.InvoiceDate,
                        d.Incoterm,
                        d.SizeContainer,
                        d.TotalContainer,
                        d.ContainerType,
                        d.EBSCIC,
                        d.DeliveryTime,
                        d.TermOfPayment,
                        d.PortOfLoading,
                        d.Destination,
                        d.IdItem,
                        d.ItemName,
                        d.UnitPrice,
                        d.ETD,
                        d.ETA,
                        d.DP,
                        d.Payment,
                        d.StartDate,
                        d.LastDate,
                        d.TotalDays,
                        d.CategoryName
                    );
                }
            }

            return dataTable;
        }


        #endregion

        #region Update

        [HttpPost("UpdateImportPIHeaderStatus")]
        public async Task<IActionResult> UpdateImportPIHeaderStatus(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/UpdateImportPIHeaderStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDataV2>>>();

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

        [HttpPost("UpdateImportPIHeaderPayment")]
        public async Task<IActionResult> UpdateImportPIHeaderPayment(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingDA/UpdateImportPIHeaderPayment", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderV2>>>();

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

        [HttpPost("UpdateImportPIHeaderDP")]
        public async Task<IActionResult> UpdateImportPIHeaderDP(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingDA/UpdateImportPIHeaderDP", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderV2>>>();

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

        [HttpPost("UpdateImportPOStatus")]
        public async Task<IActionResult> UpdateImportPOStatus(QueryModel<PurchaseHeaderRoot> data)
        {
            ResultModel<PurchaseHeaderRoot> res = new ResultModel<PurchaseHeaderRoot>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PurchaseHeaderRoot>>($"api/ImportTrackingDA/UpdateImportPOStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<PurchaseHeaderRoot>>();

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

        [HttpPost("UpdateImportPOReceiving")]
        public async Task<IActionResult> UpdateImportPOReceiving(QueryModel<PurchaseOrderReceivingRoot> data)
        {
            ResultModel<PurchaseOrderReceivingRoot> res = new ResultModel<PurchaseOrderReceivingRoot>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PurchaseOrderReceivingRoot>>($"api/ImportTrackingDA/UpdateImportPOReceiving", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<PurchaseOrderReceivingRoot>>();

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

        [HttpPost("UpdateImportPIHeaderNew")]
        public async Task<IActionResult> UpdateImportPIHeaderNew(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<ImportPIDataV2> res = new ResultModel<ImportPIDataV2>();
            IActionResult actionResult = null;

            try
            {
                string RdnName = Path.GetRandomFileName();
                data.Data.ImportPIHeaderFile.FileName = RdnName + "_" + data.Data.ImportPIHeaderFile.FileName;
                data.Data.ImportPIHeaderFile.FilePath = ImportTrackingService.getDateFolder() + "\\" + data.Data.ImportPIHeaderFile.FileName;

                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingDA/UpdateImportPIHeaderNew", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIDataV2>>();

                ImportTrackingService.SaveFile(PathFolder, data.Data.ImportPIHeaderFile.fileContent, data.Data.ImportPIHeaderFile.FileName);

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

        [HttpPost("UpdateImportPIDetailStatus")]
        public async Task<IActionResult> UpdateImportPIDetailStatus(QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingDA/UpdateImportPIDetailStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDetailV2>>>();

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

        [HttpPost("UpdateImportPIDetail")]
        public async Task<IActionResult> UpdateImportPIDetail(QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingDA/UpdateImportPIDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDetailV2>>>();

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

        [HttpPost("UpdateImportPODetailCost")]
        public async Task<IActionResult> UpdateImportPODetailCost(QueryModel<ImportPODetailV2> data)
        {
            ResultModel<QueryModel<ImportPODetailV2>> res = new ResultModel<QueryModel<ImportPODetailV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODetailV2>>($"api/ImportTrackingDA/UpdateImportPODetailCost", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPODetailV2>>>();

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

        [HttpPost("UpdateImportPODetailCostStatus")]
        public async Task<IActionResult> UpdateImportPODetailCostStatus(QueryModel<ImportPODetailV2> data)
        {
            ResultModel<QueryModel<ImportPODetailV2>> res = new ResultModel<QueryModel<ImportPODetailV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODetailV2>>($"api/ImportTrackingDA/UpdateImportPODetailCostStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPODetailV2>>>();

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

        [HttpPost("UpdateImportPISellerBank")]
        public async Task<IActionResult> UpdateImportPISellerBank(QueryModel<ImportPISellerBankV2> data)
        {
            ResultModel<QueryModel<ImportPISellerBankV2>> res = new ResultModel<QueryModel<ImportPISellerBankV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPISellerBankV2>>($"api/ImportTrackingDA/UpdateImportPISellerBank", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPISellerBankV2>>>();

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

        [HttpPost("UpdateImportPIRemarks")]
        public async Task<IActionResult> UpdateImportPIRemarks(QueryModel<ImportPIRemarksV2> data)
        {
            ResultModel<QueryModel<ImportPIRemarksV2>> res = new ResultModel<QueryModel<ImportPIRemarksV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIRemarksV2>>($"api/ImportTrackingDA/UpdateImportPIRemarks", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIRemarksV2>>>();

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

        [HttpPost("UpdateImportPIContainer")]
        public async Task<IActionResult> UpdateImportPIContainer(QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<QueryModel<ImportPIContainerV2>> res = new ResultModel<QueryModel<ImportPIContainerV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTrackingDA/UpdateImportPIContainer", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIContainerV2>>>();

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

        [HttpPost("UpdateImportPIHeaderOther")]
        public async Task<IActionResult> UpdateImportPIHeaderOther(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingDA/UpdateImportPIHeaderOther", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderV2>>>();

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

        [HttpPost("UpdateImportPIContainerStatus")]
        public async Task<IActionResult> UpdateImportPIContainerStatus(QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<QueryModel<ImportPIContainerV2>> res = new ResultModel<QueryModel<ImportPIContainerV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTrackingDA/UpdateImportPIContainerStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIContainerV2>>>();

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

        [HttpPost("UpdateImportPIOtherCost")]
        public async Task<IActionResult> UpdateImportPIOtherCost(QueryModel<ImportPIOtherCostV2> data)
        {
            ResultModel<QueryModel<ImportPIOtherCostV2>> res = new ResultModel<QueryModel<ImportPIOtherCostV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIOtherCostV2>>($"api/ImportTrackingDA/UpdateImportPIOtherCost", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIOtherCostV2>>>();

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

        [HttpPost("UpdateImportPIOtherCostStatus")]
        public async Task<IActionResult> UpdateImportPIOtherCostStatus(QueryModel<ImportPIOtherCostV2> data)
        {
            ResultModel<QueryModel<ImportPIOtherCostV2>> res = new ResultModel<QueryModel<ImportPIOtherCostV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIOtherCostV2>>($"api/ImportTrackingDA/UpdateImportPIOtherCostStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIOtherCostV2>>>();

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

        [HttpPost("UpdateImportPONotes")]
        public async Task<IActionResult> UpdateImportPONotes(QueryModel<ImportPOHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPOHeaderV2>> res = new ResultModel<QueryModel<ImportPOHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOHeaderV2>>($"api/ImportTrackingDA/UpdateImportPONotes", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPOHeaderV2>>>();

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

        [HttpPost("DeleteImportAnalisaFile")]
        public async Task<IActionResult> DeleteImportAnalisaFile(QueryModel<ImportPIHeaderFileV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderFileV2>> res = new ResultModel<QueryModel<ImportPIHeaderFileV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderFileV2>>($"api/ImportTrackingDA/DeleteImportAnalisaFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderFileV2>>>();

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

using Microsoft.AspNetCore.Mvc;
using SCBR.Models;
using SCBR.Models.DbModel;
using SCBR.Models.ImportTracking;
using SCBR.Models.Planogram;
using SCBR.Models.Stream;
using SCBR.Services;
using System.ComponentModel;
using System.Data;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SCBR.Controllers
{
    [Route("api/PlanogramBR")]
    [ApiController]
    public class PlanogramController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;

        CrossDockService CrossDockService = new CrossDockService();
        PlanogramBRService PlanogramBRService = new PlanogramBRService();
        public PlanogramController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PathFolder = config.GetValue<string>("File:Planogram:UploadFilePath");
        }
    

        [HttpPost("PlanogramGetData")]
        public async Task<IActionResult> PlanogramGetData(QueryModel<PlanogramData> data)
        {
            ResultModel<List<PlanogramModel>> res = new ResultModel<List<PlanogramModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramData>>($"api/PlanogramDA/PlanogramGetData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PlanogramModel>>>();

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

        [HttpPost("PlanogramGetDataTotalRow")]
        public async Task<IActionResult> PlanogramGetDataTotalRow(QueryModel<PlanogramData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramData>>($"api/PlanogramDA/PlanogramGetDataTotalRow", data);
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
        [HttpPost("PlanogramRepsysGetData")]
        public async Task<IActionResult> PlanogramRepsysGetData(QueryModel<PlanogramData> data)
        {
            ResultModel<List<PlanogramModel>> res = new ResultModel<List<PlanogramModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramData>>($"api/PlanogramDA/PlanogramRepsysGetData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PlanogramModel>>>();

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

        [HttpPost("PlanogramRepsysGetDataTotalRow")]
        public async Task<IActionResult> PlanogramRepsysGetDataTotalRow(QueryModel<PlanogramData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramData>>($"api/PlanogramDA/PlanogramRepsysGetDataTotalRow", data);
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

        [HttpGet("PlanogramCount")]
        public async Task<IActionResult> PlanogramCount()
        {
            ResultModel<List<PlanogramDataCount>> res = new ResultModel<List<PlanogramDataCount>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<PlanogramDataCount>>>($"api/PlanogramDA/PlanogramCount");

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

        [HttpGet("PlanogramRepsysCount")]
        public async Task<IActionResult> PlanogramRepsysCount()
        {
            ResultModel<List<PlanogramRepsysDataCount>> res = new ResultModel<List<PlanogramRepsysDataCount>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<PlanogramRepsysDataCount>>>($"api/PlanogramDA/PlanogramRepsysCount");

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
        [HttpPost("PlanogramDownload")]
        public async Task<IActionResult> PlanogramDownload(QueryModel<PlanogramDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync($"api/PlanogramDA/PlanogramDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PlanogramDownload>>>();

                if (respBody.isSuccess && respBody.Data != null && respBody.Data.Any())
                {
                    byte[] DataStream = await PlanogramBRService.GetPlanogramDataDownload(
                        ConvertToDataTablePlanogram(respBody.Data)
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

        private DataTable ConvertToDataTablePlanogram(List<PlanogramDownload> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("StoreId", typeof(string));
            dataTable.Columns.Add("StoreName", typeof(string));
            dataTable.Columns.Add("CategoryId", typeof(string));
            dataTable.Columns.Add("CategoryName", typeof(string));
            dataTable.Columns.Add("ItemNo", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("Capacity", typeof(string));
            dataTable.Columns.Add("RepsysItem", typeof(string));


            foreach (var item in data)
            {

                if (item?.PlanogramDownloadDataDetail == null || !item.PlanogramDownloadDataDetail.Any())
                    continue;

                foreach (var d in item.PlanogramDownloadDataDetail)
                {
                    if (d == null) continue;

                    dataTable.Rows.Add(
                        d.StoreId,
                        d.StoreName,
                        d.CategoryId,
                        d.CategoryName,
                        d.ItemNo,
                        d.Description,
                        d.Capacity,
                        d.RepsysItem

                    );
                }
            }

            return dataTable;
        }

        [HttpPost("PlanogramRepsysDownload")]
        public async Task<IActionResult> PlanogramRepsysDownload(QueryModel<PlanogramDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync($"api/PlanogramDA/PlanogramRepsysDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PlanogramDownload>>>();

                if (respBody.isSuccess && respBody.Data != null && respBody.Data.Any())
                {
                    byte[] DataStream = await PlanogramBRService.GetPlanogramRepsysDataDownload(
                        ConvertToDataTablePlanogramRepsys(respBody.Data)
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

        private DataTable ConvertToDataTablePlanogramRepsys(List<PlanogramDownload> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("StoreId", typeof(string));
            dataTable.Columns.Add("StoreName", typeof(string));
            dataTable.Columns.Add("CategoryId", typeof(string));
            dataTable.Columns.Add("CategoryName", typeof(string));
            dataTable.Columns.Add("ItemNo", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("Capacity", typeof(string));
            dataTable.Columns.Add("RepsysItem", typeof(string));


            foreach (var item in data)
            {

                if (item?.PlanogramDownloadDataDetail == null || !item.PlanogramDownloadDataDetail.Any())
                    continue;

                foreach (var d in item.PlanogramDownloadDataDetail)
                {
                    if (d == null) continue;

                    dataTable.Rows.Add(
                        d.StoreId,
                        d.StoreName,
                        d.CategoryId,
                        d.CategoryName,
                        d.ItemNo,
                        d.Description,
                        d.Capacity,
                        d.RepsysItem

                    );
                }
            }

            return dataTable;
        }

        [HttpPost("PlanogramGetFailedFiles")]
        public async Task<IActionResult> PlanogramGetFailedFiles(QueryModel<PlanogramFailed> data)
        {
            ResultModel<List<PlanogramFailed>> res = new ResultModel<List<PlanogramFailed>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramFailed>>($"api/PlanogramDA/PlanogramGetFailedFiles", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PlanogramFailed>>>();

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
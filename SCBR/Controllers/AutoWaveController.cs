using Microsoft.AspNetCore.Mvc;
using SCBR.Models;
using SCBR.Models.DbModel;
using SCBR.Models.AutoWave;
using SCBR.Services;
using System.Data;

namespace SCBR.Controllers
{
    [Route("api/AutoWaveBR")]
    [ApiController]
    public class AutoWaveController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        AutoWaveService AutoWaveService = new AutoWaveService();
        public AutoWaveController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
        }

        #region Get

        [HttpPost("GetAutoWaveHeaderPage")]
        public async Task<IActionResult> GetAutoWaveHeaderPage(QueryModel<AutoWaveData> data)
        {
            ResultModel<List<AutoWaveHeader>> res = new ResultModel<List<AutoWaveHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveDA/GetAutoWaveHeaderPage", data);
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
        public async Task<IActionResult> GetReceiveWMSHeaderPageTotal(QueryModel<AutoWaveData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveDA/GetAutoWaveHeaderPageTotal", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveDA/GetAutoWaveData", data);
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

        [HttpPost("GetAutoWaveStatus")]
        public async Task<IActionResult> GetAutoWaveStatus(QueryModel<string> data)
        {
            ResultModel<List<AutoWaveStatus>> res = new ResultModel<List<AutoWaveStatus>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/AutoWaveDA/GetAutoWaveStatus", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWaveDA/GetAutoWaveDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AutoWaveDownload>>>();

                byte[] DataStream = await AutoWaveService.GetAutoWaveDownloadExcel(respBody.Data);

                if (respBody.isSuccess)
                {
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


        #endregion

        #region Insert

        [HttpPost("InsertAutoWaveData")]
        public async Task<IActionResult> InsertAutoWaveData(QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new ResultModel<QueryModel<AutoWaveData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveDA/InsertAutoWaveData", data);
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

                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWaveDA/UpdateAutoWaveHeaderById", data);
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

        [HttpPost("UpdateAutoWaveData")]
        public async Task<IActionResult> UpdateAutoWaveData(QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new ResultModel<QueryModel<AutoWaveData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveDA/UpdateAutoWaveData", data);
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

        [HttpPost("UpdateAutoWaveDetailStatus")]
        public async Task<IActionResult> UpdateAutoWaveDetailStatus(QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new ResultModel<QueryModel<AutoWaveData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveDA/UpdateAutoWaveDetailStatus", data);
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

                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveDetailSplit>>($"api/AutoWaveDA/UpdateAutoWaveDetailSplitQty", data);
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

    }
}

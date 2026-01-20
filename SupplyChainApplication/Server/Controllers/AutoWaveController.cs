using Microsoft.AspNetCore.Mvc;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.AutoWave;

namespace SupplyChainApplication.Server.Controllers
{
    [Route("api/AutoWave")]
    [ApiController]
    public class AutoWaveController : Controller
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;

        public AutoWaveController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _configuration = config;
            _http.BaseAddress = new Uri(_configuration.GetValue<string>("ConnectionStrings:SCFacade"));
        }

        #region Get

        [HttpPost("GetAutoWaveHeaderPage")]
        public async Task<IActionResult> GetAutoWaveHeaderPage([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<List<AutoWaveHeader>> res = new ResultModel<List<AutoWaveHeader>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveFacade/GetAutoWaveHeaderPage", data);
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
        public async Task<IActionResult> GetAutoWaveHeaderPageTotal([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveFacade/GetAutoWaveHeaderPageTotal", data);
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
        public async Task<IActionResult> GetAutoWaveData([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<AutoWaveData> res = new ResultModel<AutoWaveData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveFacade/GetAutoWaveData", data);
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
        public async Task<IActionResult> GetAutoWaveTROts([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<AutoWaveData> res = new ResultModel<AutoWaveData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveFacade/GetAutoWaveTROts", data);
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
        public async Task<IActionResult> GetAutoWaveStatus([FromHeader(Name = "Authorization")] string token, QueryModel<string> data)
        {
            ResultModel<List<AutoWaveStatus>> res = new ResultModel<List<AutoWaveStatus>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/AutoWaveFacade/GetAutoWaveStatus", data);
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
        public async Task<IActionResult> GetAutoWaveDownload([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveHeader> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWaveFacade/GetAutoWaveDownload", data);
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
        public async Task<IActionResult> InsertAutoWaveData([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveFacade/InsertAutoWaveData", data);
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
        public async Task<IActionResult> UpdateAutoWaveHeaderById([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveHeader> data)
        {
            ResultModel<QueryModel<AutoWaveHeader>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWaveFacade/UpdateAutoWaveHeaderById", data);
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
        public async Task<IActionResult> UpdateAutoWaveDetailStatus([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveFacade/UpdateAutoWaveDetailStatus", data);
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
        public async Task<IActionResult> UpdateAutoWaveDetailSplitQty([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveDetailSplit> data)
        {
            ResultModel<QueryModel<AutoWaveDetailSplit>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveDetailSplit>>($"api/AutoWaveFacade/UpdateAutoWaveDetailSplitQty", data);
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
        public async Task<IActionResult> SentScale([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWaveFacade/SentScale", data);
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

        [HttpPost("waveMasters")]
        public async Task<IActionResult> waveMasters([FromHeader(Name = "Authorization")] string token, QueryModel<AutoWaveHeader> data)
        {
            ResultModel<List<AutoWaveMasterWave>> res = new();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWaveFacade/waveMasters", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AutoWaveMasterWave>>>();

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

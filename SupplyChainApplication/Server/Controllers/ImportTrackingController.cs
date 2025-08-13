using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using SupplyChainApplication.Shared.MainModel.Stream;
using System.Collections.Generic;
using static System.Net.WebRequestMethods;

namespace SupplyChainApplication.Server.Controllers
{

    [Route("api/ImportTracking")]
    [ApiController]
    public class ImportTrackingController : Controller
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;

        public ImportTrackingController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _configuration = config;
            _http.BaseAddress = new Uri(_configuration.GetValue<string>("ConnectionStrings:SCFacade"));
        }

        #region Insert

        [HttpPost("InsertImportHeader")]
        public async Task<IActionResult> InsertImportHeader([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<QueryModel<ImportDataV2>> res = new ResultModel<QueryModel<ImportDataV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingFacade/InsertImportHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataV2>>>();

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
        public async Task<IActionResult> InsertImportPIHeader([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/InsertImportPIHeader", data);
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

        [HttpPost("InsertImportPIHeaderNew")]
        public async Task<IActionResult> InsertImportPIHeaderNew([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/InsertImportPIHeaderNew", data);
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

        [HttpPost("InsertImportPODetail")]
        public async Task<IActionResult> InsertImportPODetail([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPODataV2> data)
        {
            ResultModel<QueryModel<ImportPODataV2>> res = new ResultModel<QueryModel<ImportPODataV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODataV2>>($"api/ImportTrackingFacade/InsertImportPODetail", data);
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
        public async Task<IActionResult> InsertImportPIHeaderETA([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderETDV2>> res = new ResultModel<QueryModel<ImportPIHeaderETDV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingFacade/InsertImportPIHeaderETA", data);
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
        public async Task<IActionResult> InsertImportPIHeaderETD([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderETDV2>> res = new ResultModel<QueryModel<ImportPIHeaderETDV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingFacade/InsertImportPIHeaderETD", data);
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
        public async Task<IActionResult> InsertImportPIDetail([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingFacade/InsertImportPIDetail", data);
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
        public async Task<IActionResult> InsertImportAnalisa([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/InsertImportAnalisa", data);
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

        #endregion

        #region Get

        #region IT Facade

        [HttpGet("GetPort")]
        public async Task<IActionResult> GetPort([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<ImportPortResultV2> res = new ResultModel<ImportPortResultV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportPortResultV2>>($"api/ImportTrackingFacade/GetPort");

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

        [HttpGet("GetCurrency")]
        public async Task<IActionResult> GetCurrency([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<ImportCurrencyResultV2> res = new ResultModel<ImportCurrencyResultV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportCurrencyResultV2>>($"api/ImportTrackingFacade/GetCurrency");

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

        [HttpPost("GetVendor")]
        public async Task<IActionResult> GetVendor([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportRequestVendorResultV2> res = new ResultModel<ImportRequestVendorResultV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingFacade/GetVendor", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportRequestVendorResultV2>>();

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

        [HttpPost("GetItem")]
        public async Task<IActionResult> GetItem([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportRequestItemResultV2> res = new ResultModel<ImportRequestItemResultV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingFacade/GetItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportRequestItemResultV2>>();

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

        [HttpPost("GetPrice")]
        public async Task<IActionResult> GetPrice([FromHeader(Name = "Authorization")] string token, QueryModel<List<ImportPIPriceRequest>> data)
        {
            ResultModel<ImportPIPriceRespond> res = new ResultModel<ImportPIPriceRespond>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<ImportPIPriceRequest>>>($"api/ImportTrackingFacade/GetPrice", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIPriceRespond>>();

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

        [HttpPost("GetImportHeader")]
        public async Task<IActionResult> GetImportHeader([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<List<ImportDataV2>> res = new ResultModel<List<ImportDataV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingFacade/GetImportHeader", data);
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
        public async Task<IActionResult> GetImportHeaderTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingFacade/GetImportHeaderTotalRow", data);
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
        public async Task<IActionResult> GetImportHeaderById([FromHeader(Name = "Authorization")] string token, QueryModel<ImportHeaderV2> data)
        {
            ResultModel<ImportHeaderV2> res = new ResultModel<ImportHeaderV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderV2>>($"api/ImportTrackingFacade/GetImportHeaderById", data);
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
        public async Task<IActionResult> GetImportHeaderByIdCode([FromHeader(Name = "Authorization")] string token, QueryModel<ImportHeaderV2> data)
        {
            ResultModel<ImportHeaderV2> res = new ResultModel<ImportHeaderV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderV2>>($"api/ImportTrackingFacade/GetImportHeaderByIdCode", data);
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
        public async Task<IActionResult> GetImportHeaderTracking([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<List<SupplyChainApplication.Shared.MainModel.ImportTracking.ImportTrackingV2>> res = new ResultModel<List<SupplyChainApplication.Shared.MainModel.ImportTracking.ImportTrackingV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingFacade/GetImportHeaderTracking", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SupplyChainApplication.Shared.MainModel.ImportTracking.ImportTrackingV2>>>();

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
        public async Task<IActionResult> GetImportDetail([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingFacade/GetImportDetail", data);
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
        public async Task<IActionResult> GetImportDetailByIdCode([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingFacade/GetImportDetailByIdCode", data);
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
        public async Task<IActionResult> GetImportHeaderFile([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingFacade/GetImportHeaderFile", data);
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

        [HttpPost("GetImportPIContainer")]
        public async Task<IActionResult> GetImportPIContainer([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<ImportPIContainerV2> res = new ResultModel<ImportPIContainerV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTrackingFacade/GetImportPIContainer", data);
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
        public async Task<IActionResult> GetImportPIDetail([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<List<ImportPIDetailV2>> res = new ResultModel<List<ImportPIDetailV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingFacade/GetImportPIDetail", data);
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
        public async Task<IActionResult> GetImportPIHeader([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIDataV2>> res = new ResultModel<List<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/GetImportPIHeader", data);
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
        public async Task<IActionResult> GetImportPIHeaderTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/GetImportPIHeaderTotalRow", data);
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
        public async Task<IActionResult> GetImportPIHeaderById([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<ImportPIDataV2> res = new ResultModel<ImportPIDataV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingFacade/GetImportPIHeaderById", data);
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
        public async Task<IActionResult> GetImportPIHeaderFile([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderFileV2> data)
        {
            ResultModel<ImportPIHeaderFileV2> res = new ResultModel<ImportPIHeaderFileV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderFileV2>>($"api/ImportTrackingFacade/GetImportPIHeaderFile", data);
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
        public async Task<IActionResult> GetImportPIHeaderTracking([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderTrackingV2> data)
        {
            ResultModel<List<ImportPIHeaderTrackingV2>> res = new ResultModel<List<ImportPIHeaderTrackingV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderTrackingV2>>($"api/ImportTrackingFacade/GetImportPIHeaderTracking", data);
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
        public async Task<IActionResult> GetImportPIRemarks([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIRemarksV2> data)
        {
            ResultModel<ImportPIRemarksV2> res = new ResultModel<ImportPIRemarksV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIRemarksV2>>($"api/ImportTrackingFacade/GetImportPIRemarks", data);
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
        public async Task<IActionResult> GetImportPISellerBank([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPISellerBankV2> data)
        {
            ResultModel<ImportPISellerBankV2> res = new ResultModel<ImportPISellerBankV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPISellerBankV2>>($"api/ImportTrackingFacade/GetImportPISellerBank", data);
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
        public async Task<IActionResult> GetImportMasterCurrency([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<ImportMasterCurrencyV2>> res = new ResultModel<List<ImportMasterCurrencyV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterCurrencyV2>>>($"api/ImportTrackingFacade/GetImportMasterCurrency");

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
        public async Task<IActionResult> GetImportMasterStatus([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<ImportMasterStatusV2>> res = new ResultModel<List<ImportMasterStatusV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterStatusV2>>>($"api/ImportTrackingFacade/GetImportMasterStatus");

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
        public async Task<IActionResult> GetImportMasterCost([FromHeader(Name = "Authorization")] string token, QueryModel<MasterCostV2> data)
        {
            ResultModel<List<MasterCostV2>> res = new ResultModel<List<MasterCostV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<MasterCostV2>>($"api/ImportTrackingFacade/GetImportMasterCost", data);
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
        public async Task<IActionResult> GetImportPOHeaderByIdPI([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<List<ImportPOHeaderV2>> res = new ResultModel<List<ImportPOHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingFacade/GetImportPOHeaderByIdPI", data);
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
        public async Task<IActionResult> GetImportPOHeaderById([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPOHeaderV2> data)
        {
            ResultModel<ImportPODataV2> res = new ResultModel<ImportPODataV2>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOHeaderV2>>($"api/ImportTrackingFacade/GetImportPOHeaderById", data);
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
        public async Task<IActionResult> GetImportPIHeaderETA([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<List<ImportPIHeaderETDV2>> res = new ResultModel<List<ImportPIHeaderETDV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingFacade/GetImportPIHeaderETA", data);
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
        public async Task<IActionResult> GetImportPIHeaderETD([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<List<ImportPIHeaderETDV2>> res = new ResultModel<List<ImportPIHeaderETDV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingFacade/GetImportPIHeaderETD", data);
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

        [HttpPost("GetImportPOReceiving")]
        public async Task<IActionResult> GetImportPOReceiving([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPOReceivingV2> data)
        {
            ResultModel<List<ImportPOReceivingV2>> res = new ResultModel<List<ImportPOReceivingV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOReceivingV2>>($"api/ImportTrackingFacade/GetImportPOReceiving", data);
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
        public async Task<IActionResult> QuotationNonCeramic([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingFacade/QuotationNonCeramic", data);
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

        [HttpPost("QuotationCeramic")]
        public async Task<IActionResult> QuotationCeramic([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingFacade/QuotationCeramic", data);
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

        [HttpGet("GetImportPIExport")]
        public async Task<IActionResult> GetImportPIExport([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/ImportTrackingFacade/GetImportPIExport");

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

        [HttpGet("GetImportMasterDestination")]
        public async Task<IActionResult> GetImportMasterDestination([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingFacade/GetImportMasterDestination");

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
        public async Task<IActionResult> GetImportMasterIncoTerm([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingFacade/GetImportMasterIncoTerm");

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
        public async Task<IActionResult> GetImportMasterLoading([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingFacade/GetImportMasterLoading");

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
        public async Task<IActionResult> GetImportMasterTOP([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingFacade/GetImportMasterTOP");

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
        public async Task<IActionResult> GetImportMasterEBSCIC([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingFacade/GetImportMasterEBSCIC");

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
        public async Task<IActionResult> GetImportSuggestFile([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/GetImportSuggestFile", data);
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

        [HttpPost("GetImportAnalisaFile")]
        public async Task<IActionResult> GetImportAnalisaFile([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/GetImportAnalisaFile", data);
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

        [HttpPost("GetImportPIFile")]
        public async Task<IActionResult> GetImportPIFile([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/GetImportPIFile/GetImportPIHeaderFile", data);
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

        [HttpGet("GetImportPIExportCost")]
        public async Task<IActionResult> GetImportPIExportCost([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/ImportTrackingFacade/GetImportPIExportCost");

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

        [HttpGet("GetImportPIExportOutstanding")]
        public async Task<IActionResult> GetImportPIExportOutstanding([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/ImportTrackingFacade/GetImportPIExportOutstanding");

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

        [HttpPost("GetImportPOCost")]
        public async Task<IActionResult> GetImportPOCost([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPOCost_2_V2> data)
        {
            ResultModel<List<ImportPOCost_2_V2>> res = new ResultModel<List<ImportPOCost_2_V2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOCost_2_V2>>($"api/ImportTrackingFacade/GetImportPOCost", data);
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
        public async Task<IActionResult> GetImportProgress([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIExportV2>> res = new ResultModel<List<ImportPIExportV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/GetImportProgress", data);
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
        public async Task<IActionResult> GetImportProgressTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/GetImportProgressTotalRow", data);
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
        /////////////////////////// NEW /////////////////////////////////
        
        [HttpPost("GetImportPIHeaderIdStatusTotalRow")]
        public async Task<IActionResult> GetImportPIHeaderIdStatusTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/GetImportPIHeaderIdStatusTotalRow", data);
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
        public async Task<IActionResult> GetImportPIHeaderIdStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIDataV2>> res = new ResultModel<List<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/GetImportPIHeaderIdStatus", data);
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



        [HttpGet("GetYear")]
        public async Task<IActionResult> GetYear([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<Year>> res = new ResultModel<List<Year>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<Year>>>($"api/ImportTrackingFacade/GetYear");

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
        public async Task<IActionResult> GetImportPIExportDownload([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataDownloadV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataDownloadV2>>($"api/ImportTrackingFacade/GetImportPIExportDownload", data);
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

        #region Update

        [HttpPost("UpdateImportPIHeaderStatus")]
        public async Task<IActionResult> UpdateImportPIHeaderStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/UpdateImportPIHeaderStatus", data);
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
        public async Task<IActionResult> UpdateImportPIHeaderPayment([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingFacade/UpdateImportPIHeaderPayment", data);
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
        public async Task<IActionResult> UpdateImportPIHeaderDP([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingFacade/UpdateImportPIHeaderDP", data);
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

        [HttpPost("UpdateImportPIHeaderNew")]
        public async Task<IActionResult> UpdateImportPIHeaderNew([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingFacade/UpdateImportPIHeaderNew", data);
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

        [HttpPost("UpdateImportPIDetailStatus")]
        public async Task<IActionResult> UpdateImportPIDetailStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingFacade/UpdateImportPIDetailStatus", data);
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
        public async Task<IActionResult> UpdateImportPIDetail([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingFacade/UpdateImportPIDetail", data);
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
        public async Task<IActionResult> UpdateImportPODetailCost([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPODetailV2> data)
        {
            ResultModel<QueryModel<ImportPODetailV2>> res = new ResultModel<QueryModel<ImportPODetailV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODetailV2>>($"api/ImportTrackingFacade/UpdateImportPODetailCost", data);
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
        public async Task<IActionResult> UpdateImportPODetailCostStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPODetailV2> data)
        {
            ResultModel<QueryModel<ImportPODetailV2>> res = new ResultModel<QueryModel<ImportPODetailV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODetailV2>>($"api/ImportTrackingFacade/UpdateImportPODetailCostStatus", data);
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
        public async Task<IActionResult> UpdateImportPISellerBank([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPISellerBankV2> data)
        {
            ResultModel<QueryModel<ImportPISellerBankV2>> res = new ResultModel<QueryModel<ImportPISellerBankV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPISellerBankV2>>($"api/ImportTrackingFacade/UpdateImportPISellerBank", data);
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
        public async Task<IActionResult> UpdateImportPIRemarks([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIRemarksV2> data)
        {
            ResultModel<QueryModel<ImportPIRemarksV2>> res = new ResultModel<QueryModel<ImportPIRemarksV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIRemarksV2>>($"api/ImportTrackingFacade/UpdateImportPIRemarks", data);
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
        public async Task<IActionResult> UpdateImportPIContainer([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<QueryModel<ImportPIContainerV2>> res = new ResultModel<QueryModel<ImportPIContainerV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTrackingFacade/UpdateImportPIContainer", data);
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
        public async Task<IActionResult> UpdateImportPIHeaderOther([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingFacade/UpdateImportPIHeaderOther", data);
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
        public async Task<IActionResult> UpdateImportPIContainerStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<QueryModel<ImportPIContainerV2>> res = new ResultModel<QueryModel<ImportPIContainerV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTrackingFacade/UpdateImportPIContainerStatus", data);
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
        public async Task<IActionResult> UpdateImportPIOtherCost([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIOtherCostV2> data)
        {
            ResultModel<QueryModel<ImportPIOtherCostV2>> res = new ResultModel<QueryModel<ImportPIOtherCostV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIOtherCostV2>>($"api/ImportTrackingFacade/UpdateImportPIOtherCost", data);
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
        public async Task<IActionResult> UpdateImportPIOtherCostStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIOtherCostV2> data)
        {
            ResultModel<QueryModel<ImportPIOtherCostV2>> res = new ResultModel<QueryModel<ImportPIOtherCostV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIOtherCostV2>>($"api/ImportTrackingFacade/UpdateImportPIOtherCostStatus", data);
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
        public async Task<IActionResult> UpdateImportPONotes([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPOHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPOHeaderV2>> res = new ResultModel<QueryModel<ImportPOHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOHeaderV2>>($"api/ImportTrackingFacade/UpdateImportPONotes", data);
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
        public async Task<IActionResult> DeleteImportAnalisaFile([FromHeader(Name = "Authorization")] string token, QueryModel<ImportPIHeaderFileV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderFileV2>> res = new ResultModel<QueryModel<ImportPIHeaderFileV2>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderFileV2>>($"api/ImportTrackingFacade/DeleteImportAnalisaFile", data);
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

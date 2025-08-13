using Microsoft.AspNetCore.Mvc;
using System.Data;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.ImportTracking;
using SCFacade.Models.Stream;
using SCFacade.Services;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;

namespace SCFacade.Controllers
{
    [Route("api/ImportTrackingFacade")]
    [Authorize]
    [ApiController]
    public class ImportTrackingController : Controller
    {
        private readonly HttpClient _http;
        ImportTrackingService ImportTrackingService = new ImportTrackingService();
        string Audience;
        string Issuer;
        string IssuerSigningKey;

        string ImportTrackingUser = string.Empty;
        string ImportTrackingPassword = string.Empty;
        string ImportTrackingAppId = string.Empty;
        string ImportTrackingUrl = string.Empty;

        string ImportTrackingUser2 = string.Empty;
        string ImportTrackingPassword2 = string.Empty;
        string ImportTrackingAppId2 = string.Empty;
        string ImportTrackingUrl2 = string.Empty;

        public ImportTrackingController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:SCBR"));
            Audience = config.GetValue<string>("Auth:Audience");
            Issuer = config.GetValue<string>("Auth:Issuer");
            IssuerSigningKey = config.GetValue<string>("Auth:IssuerSigningKey");
            ImportTrackingUser = config.GetValue<string>("ImportTrackingAuth:userName");
            ImportTrackingPassword = config.GetValue<string>("ImportTrackingAuth:password");
            ImportTrackingAppId = config.GetValue<string>("ImportTrackingAuth:fromApplicationId");
            ImportTrackingUrl = config.GetValue<string>("ConnectionStrings:ImportAPI");

            ImportTrackingUser2 = config.GetValue<string>("RequestToken:userName");
            ImportTrackingPassword2 = config.GetValue<string>("RequestToken:password");
            ImportTrackingAppId2 = config.GetValue<string>("RequestToken:fromApplicationId");
            ImportTrackingUrl2 = config.GetValue<string>("ConnectionStrings:ITAPI");
        }

        #region insert

        [HttpPost("InsertImportHeader")]
        public async Task<IActionResult> InsertImportHeader(QueryModel<ImportDataV2> data)
        {
            ResultModel<QueryModel<ImportDataV2>> res = new ResultModel<QueryModel<ImportDataV2>>();
            IActionResult actionResult = null;

            try
            {
                string Token = await ImportTrackingService.GetToken(ImportTrackingAppId, ImportTrackingUrl, ImportTrackingUser, ImportTrackingPassword);

                if (Token != string.Empty)
                {
                    Task<string> CheckItem = Task.Run(() => ImportTrackingService.CheckItem(ImportTrackingUrl, Token, data.Data));
                    Task<string> CheckVendor = Task.Run(() => ImportTrackingService.CheckVendor(ImportTrackingUrl, Token, data.Data));

                    await Task.WhenAll(CheckItem, CheckVendor);

                    if (CheckItem.Result == string.Empty && CheckVendor.Result == string.Empty)
                    {
                        var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingBR/InsertImportHeader", data);
                        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataV2>>>();

                        res.Data = respBody.Data;
                        res.isSuccess = respBody.isSuccess;
                        res.ErrorCode = respBody.ErrorCode;
                        res.ErrorMessage = respBody.ErrorMessage;
                    }
                    else
                    {
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "Invalid data " + CheckItem.Result + " " + CheckVendor.Result;
                    }
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "Token Invalid..!";
                }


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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/InsertImportPIHeader", data);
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
        public async Task<IActionResult> InsertImportPIHeaderNew(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/InsertImportPIHeaderNew", data);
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
        public async Task<IActionResult> InsertImportPODetail(QueryModel<ImportPODataV2> data)
        {
            ResultModel<QueryModel<ImportPODataV2>> res = new ResultModel<QueryModel<ImportPODataV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODataV2>>($"api/ImportTrackingBR/InsertImportPODetail", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingBR/InsertImportPIHeaderETA", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingBR/InsertImportPIHeaderETD", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingBR/InsertImportPIDetail", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/InsertImportAnalisa", data);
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

        #region IT Faacade

        [HttpGet("GetPort")]
        public async Task<IActionResult> GetPort()
        {
            ResultModel<ImportPortResultV2> res = new ResultModel<ImportPortResultV2>();
            ImportPortResultV2 result = new ImportPortResultV2();
            IActionResult actionResult = null;

            try
            {
                string Token = await ImportTrackingService.GetToken(ImportTrackingAppId, ImportTrackingUrl, ImportTrackingUser, ImportTrackingPassword);

                if (Token != string.Empty)
                {
                    result = ImportTrackingService.GetPort(ImportTrackingUrl, Token).Result;

                    if (result.Data != null)
                    {
                        res.Data = result;
                        res.isSuccess = true;
                        res.ErrorCode = string.Empty;
                        res.ErrorMessage = string.Empty;
                    }
                    else
                    {
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = string.Empty;
                        res.ErrorMessage = "";
                    }
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "Token Invalid..!";
                }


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

        [HttpGet("GetCurrency")]
        public async Task<IActionResult> GetCurrency()
        {
            ResultModel<ImportCurrencyResultV2> res = new ResultModel<ImportCurrencyResultV2>();
            ImportCurrencyResultV2 result = new ImportCurrencyResultV2();
            IActionResult actionResult = null;

            try
            {
                string Token = await ImportTrackingService.GetToken(ImportTrackingAppId, ImportTrackingUrl, ImportTrackingUser, ImportTrackingPassword);

                if (Token != string.Empty)
                {
                    result = ImportTrackingService.GetCurrency(ImportTrackingUrl, Token).Result;

                    if (result.Data != null)
                    {
                        res.Data.Data = result.Data;
                        res.isSuccess = true;
                        res.ErrorCode = string.Empty;
                        res.ErrorMessage = string.Empty;
                    }
                    else
                    {
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = string.Empty;
                        res.ErrorMessage = "";
                    }
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "Token Invalid..!";
                }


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

        [HttpPost("GetVendor")]
        public async Task<IActionResult> GetVendor(QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportRequestVendorResultV2> res = new ResultModel<ImportRequestVendorResultV2>();
            ImportRequestVendorResultV2 result = new ImportRequestVendorResultV2();
            IActionResult actionResult = null;

            try
            {
                string Token = await ImportTrackingService.GetToken(ImportTrackingAppId, ImportTrackingUrl, ImportTrackingUser, ImportTrackingPassword);



                if (Token != string.Empty)
                {
                    result = ImportTrackingService.GetVendor(ImportTrackingUrl, Token, data.Data).Result;

                    if (result.Data != null)
                    {
                        res.Data = result;
                        res.isSuccess = true;
                        res.ErrorCode = string.Empty;
                        res.ErrorMessage = string.Empty;
                    }
                    else
                    {
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = string.Empty;
                        res.ErrorMessage = "";
                    }
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "Token Invalid..!";
                }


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

        [HttpPost("GetItem")]
        public async Task<IActionResult> GetItem(QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportRequestItemResultV2> res = new ResultModel<ImportRequestItemResultV2>();
            ImportRequestItemResultV2 result = new ImportRequestItemResultV2();
            IActionResult actionResult = null;

            try
            {
                string Token = await ImportTrackingService.GetToken(ImportTrackingAppId, ImportTrackingUrl, ImportTrackingUser, ImportTrackingPassword);

                if (Token != string.Empty)
                {
                    result = ImportTrackingService.GetItem(ImportTrackingUrl, Token, data.Data).Result;

                    if (result.Data != null)
                    {
                        res.Data = result;
                        res.isSuccess = true;
                        res.ErrorCode = string.Empty;
                        res.ErrorMessage = string.Empty;
                    }
                    else
                    {
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = string.Empty;
                        res.ErrorMessage = "";
                    }
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "Token Invalid..!";
                }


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

        [HttpPost("GetPrice")]
        public async Task<IActionResult> GetPrice(QueryModel<List<ImportPIPriceRequest>> data)
        {
            ResultModel<ImportPIPriceRespond> res = new ResultModel<ImportPIPriceRespond>();
            ImportPIPriceRespond result = new ImportPIPriceRespond();
            IActionResult actionResult = null;

            try
            {
                string Token = await ImportTrackingService.GetToken(ImportTrackingAppId2, ImportTrackingUrl2, ImportTrackingUser2, ImportTrackingPassword2);

                if (Token != string.Empty)
                {
                    result = ImportTrackingService.CheckPrice(ImportTrackingUrl2, Token, data.Data).Result;

                    if (result.Data != null)
                    {
                        res.Data = result;
                        res.isSuccess = true;
                        res.ErrorCode = string.Empty;
                        res.ErrorMessage = string.Empty;
                    }
                    else
                    {
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = string.Empty;
                        res.ErrorMessage = "";
                    }
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "Token Invalid..!";
                }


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


        [HttpPost("GetImportHeader")]
        public async Task<IActionResult> GetImportHeader(QueryModel<ImportDataV2> data)
        {
            ResultModel<List<ImportDataV2>> res = new ResultModel<List<ImportDataV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingBR/GetImportHeader", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingBR/GetImportHeaderTotalRow", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderV2>>($"api/ImportTrackingBR/GetImportHeaderById", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderV2>>($"api/ImportTrackingBR/GetImportHeaderByIdCode", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingBR/GetImportHeaderTracking", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingBR/GetImportDetail", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingBR/GetImportDetailByIdCode", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTrackingBR/GetImportHeaderFile", data);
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
        public async Task<IActionResult> GetImportPIContainer(QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<ImportPIContainerV2> res = new ResultModel<ImportPIContainerV2>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTrackingBR/GetImportPIContainer", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingBR/GetImportPIDetail", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/GetImportPIHeader", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/GetImportPIHeaderTotalRow", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingBR/GetImportPIHeaderById", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderFileV2>>($"api/ImportTrackingBR/GetImportPIHeaderFile", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderTrackingV2>>($"api/ImportTrackingBR/GetImportPIHeaderTracking", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIRemarksV2>>($"api/ImportTrackingBR/GetImportPIRemarks", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPISellerBankV2>>($"api/ImportTrackingBR/GetImportPISellerBank", data);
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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterCurrencyV2>>>($"api/ImportTrackingBR/GetImportMasterCurrency");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterStatusV2>>>($"api/ImportTrackingBR/GetImportMasterStatus");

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
                var result = await _http.PostAsJsonAsync<QueryModel<MasterCostV2>>($"api/ImportTrackingBR/GetImportMasterCost", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingBR/GetImportPOHeaderByIdPI", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOHeaderV2>>($"api/ImportTrackingBR/GetImportPOHeaderById", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingBR/GetImportPIHeaderETA", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTrackingBR/GetImportPIHeaderETD", data);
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
                var result = await _http.GetFromJsonAsync<ResultModel<PurchaseHeaderRoot>>($"api/ImportTrackingBR/GetImportPOOutstanding");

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOReceivingV2>>($"api/ImportTrackingBR/GetImportPOReceiving", data);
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
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;
            ImportRequestVendorResultV2 ResData = new ImportRequestVendorResultV2();
            ImportPIPriceRespond ResDataPrice = new ImportPIPriceRespond();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingBR/QuotationNonCeramic", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIDataV2>>();

                string Token = await ImportTrackingService.GetToken(ImportTrackingAppId, ImportTrackingUrl, ImportTrackingUser, ImportTrackingPassword);
                string Token2 = await ImportTrackingService.GetToken(ImportTrackingAppId2, ImportTrackingUrl2, ImportTrackingUser2, ImportTrackingPassword2);

                if (Token != string.Empty && Token2 != string.Empty)
                {
                    QueryModel<ImportDataV2> val = new QueryModel<ImportDataV2>();
                    val.Data = new ImportDataV2();
                    val.Data.ImportHeader.IdVendor = respBody.Data.ImportPIHeader.IdVendor;
                    ResData = ImportTrackingService.GetVendor(ImportTrackingUrl, Token, val.Data).Result;


                    List<ImportPIPriceRequest> price = new List<ImportPIPriceRequest>();
                    foreach (var dataitem in respBody.Data.ImportPIDetail)
                    {
                        ImportPIPriceRequest tmp = new ImportPIPriceRequest();

                        tmp.ItemNo = dataitem.IdItem;
                        tmp.VendorNo = respBody.Data.ImportPIHeader.IdVendor;
                        tmp.StoreGroup = respBody.Data.ImportPIHeader.IdSite;
                        tmp.StartDate = DateTime.Now;
                        tmp.PurhaseUOM = dataitem.UOM;
                        tmp.SalesUOM = string.Empty;
                        tmp.FphNo = string.Empty;
                        tmp.Currency = respBody.Data.ImportPIHeader.IdCurrency;
                        price.Add(tmp);
                    }
                    ResDataPrice = ImportTrackingService.CheckPrice(ImportTrackingUrl2, Token2, price).Result;

                }

                byte[] DataStream = await ImportTrackingService.QuotationNonCeramic(respBody.Data, _http, (ResData.Data.FirstOrDefault()?.Address ?? string.Empty) + " " + (ResData.Data.FirstOrDefault()?.Address2 ?? string.Empty),
                    ResData.Data.FirstOrDefault()?.PhoneNo_ ?? string.Empty, ResDataPrice);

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

        [HttpPost("QuotationCeramic")]
        public async Task<IActionResult> QuotationCeramic(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;
            ImportRequestVendorResultV2 ResData = new ImportRequestVendorResultV2();
            ImportPIPriceRespond ResDataPrice = new ImportPIPriceRespond();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingBR/QuotationNonCeramic", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIDataV2>>();

                string Token = await ImportTrackingService.GetToken(ImportTrackingAppId, ImportTrackingUrl, ImportTrackingUser, ImportTrackingPassword);
                string Token2 = await ImportTrackingService.GetToken(ImportTrackingAppId2, ImportTrackingUrl2, ImportTrackingUser2, ImportTrackingPassword2);

                if (Token != string.Empty && Token2 != string.Empty)
                {
                    QueryModel<ImportDataV2> val = new QueryModel<ImportDataV2>();
                    val.Data = new ImportDataV2();
                    val.Data.ImportHeader.IdVendor = respBody.Data.ImportPIHeader.IdVendor;
                    ResData = ImportTrackingService.GetVendor(ImportTrackingUrl, Token, val.Data).Result;


                    List<ImportPIPriceRequest> price = new List<ImportPIPriceRequest>();
                    foreach (var dataitem in respBody.Data.ImportPIDetail)
                    {
                        ImportPIPriceRequest tmp = new ImportPIPriceRequest();

                        tmp.ItemNo = dataitem.IdItem;
                        tmp.VendorNo = respBody.Data.ImportPIHeader.IdVendor;
                        tmp.StoreGroup = respBody.Data.ImportPIHeader.IdSite;
                        tmp.StartDate = DateTime.Now;
                        tmp.PurhaseUOM = dataitem.UOM;
                        tmp.SalesUOM = string.Empty;
                        tmp.FphNo = string.Empty;
                        tmp.Currency = respBody.Data.ImportPIHeader.IdCurrency;
                        price.Add(tmp);
                    }
                    ResDataPrice = ImportTrackingService.CheckPrice(ImportTrackingUrl2, Token2, price).Result;

                }

                byte[] DataStream = await ImportTrackingService.QuotationCeramic(respBody.Data, _http, (ResData.Data.FirstOrDefault()?.Address ?? string.Empty) + " " + (ResData.Data.FirstOrDefault()?.Address2 ?? string.Empty),
                    ResData.Data.FirstOrDefault()?.PhoneNo_ ?? string.Empty, ResDataPrice);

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

        [HttpGet("GetImportPIExport")]
        public async Task<IActionResult> GetImportPIExport()
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/ImportTrackingBR/GetImportPIExport");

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
        public async Task<IActionResult> GetImportMasterDestination()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingBR/GetImportMasterDestination");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingBR/GetImportMasterIncoTerm");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingBR/GetImportMasterLoading");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingBR/GetImportMasterTOP");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingBR/GetImportMasterEBSCIC");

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/GetImportSuggestFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                res.Data = respBody.Data;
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/GetImportAnalisaFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                res.Data = respBody.Data;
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/GetImportPIFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                res.Data = respBody.Data;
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
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/ImportTrackingBR/GetImportPIExportCost");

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
        public async Task<IActionResult> GetImportPIExportOutstanding()
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/ImportTrackingBR/GetImportPIExportOutstanding");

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
        public async Task<IActionResult> GetImportPOCost(QueryModel<ImportPOCost_2_V2> data)
        {
            ResultModel<List<ImportPOCost_2_V2>> res = new ResultModel<List<ImportPOCost_2_V2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOCost_2_V2>>($"api/ImportTrackingBR/GetImportPOCost", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/GetImportProgress", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/GetImportProgressTotalRow", data);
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

        //////////////////////////// NEW //////////////////////////////////

        [HttpPost("GetImportPIHeaderIdStatusTotalRow")]
        public async Task<IActionResult> GetImportPIHeaderIdStatusTotalRow(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/GetImportPIHeaderIdStatusTotalRow", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/GetImportPIHeaderIdStatus", data);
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
        public async Task<IActionResult> GetYear()
        {
            ResultModel<List<Year>> res = new ResultModel<List<Year>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<Year>>>($"api/ImportTrackingBR/GetYear");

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataDownloadV2>>($"api/ImportTrackingBR/GetImportPIExportDownload", data);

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
        public async Task<IActionResult> UpdateImportPIHeaderStatus(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/UpdateImportPIHeaderStatus", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingBR/UpdateImportPIHeaderPayment", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingBR/UpdateImportPIHeaderDP", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<PurchaseHeaderRoot>>($"api/ImportTrackingBR/UpdateImportPOStatus", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<PurchaseOrderReceivingRoot>>($"api/ImportTrackingBR/UpdateImportPOReceiving", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTrackingBR/UpdateImportPIHeaderNew", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIDataV2>>();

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingBR/UpdateImportPIDetailStatus", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTrackingBR/UpdateImportPIDetail", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODetailV2>>($"api/ImportTrackingBR/UpdateImportPODetailCost", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODetailV2>>($"api/ImportTrackingBR/UpdateImportPODetailCostStatus", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPISellerBankV2>>($"api/ImportTrackingBR/UpdateImportPISellerBank", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIRemarksV2>>($"api/ImportTrackingBR/UpdateImportPIRemarks", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTrackingBR/UpdateImportPIContainer", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTrackingBR/UpdateImportPIHeaderOther", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTrackingBR/UpdateImportPIContainerStatus", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIOtherCostV2>>($"api/ImportTrackingBR/UpdateImportPIOtherCost", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIOtherCostV2>>($"api/ImportTrackingBR/UpdateImportPIOtherCostStatus", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOHeaderV2>>($"api/ImportTrackingBR/UpdateImportPONotes", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderFileV2>>($"api/ImportTrackingBR/DeleteImportAnalisaFile", data);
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

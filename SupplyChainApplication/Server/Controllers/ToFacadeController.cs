using Microsoft.AspNetCore.Mvc;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Server.Services;
using Microsoft.Extensions.Configuration;
using static System.Net.WebRequestMethods;
using Microsoft.AspNetCore.Components.Forms;
using System.Text;
using System.Net.Http.Json;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;
using Irony.Parsing;


namespace SupplyChainApplication.Server.Controllers
{

    [Route("api/ToFacade")]
    [ApiController]
    public class ImportController : ControllerBase
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;
        LoginService LoginService = new LoginService();


        public ImportController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _configuration = config;
            _http.BaseAddress = new Uri(_configuration.GetValue<string>("ConnectionStrings:SCFacade"));
        }


        [HttpPost("Authenticate")]
        public async Task<IActionResult> Authenticate(FacadeLogin data)
        {
            ResultModel<FacadeLoginResponse> res = new ResultModel<FacadeLoginResponse>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<FacadeLogin>("api/Login/Authenticate", data);

                if (result.IsSuccessStatusCode)
                {

                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<FacadeLoginResponse>>();

                    if (respBody.Data != null)
                    {
                        res.Data = respBody.Data;

                        res.isSuccess = result.IsSuccessStatusCode;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Login Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = respBody.Data;
                        // res.Data.token = string.Empty;

                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Login Failed";

                        actionResult = Ok(respBody);
                    }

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

        [HttpPost("getUserModule")]
        public async Task<IActionResult> getUserModule([FromHeader(Name = "Authorization")] string token, FacadeUserModule data)
        {
            ResultModel<List<FacadeUserModuleResp>> res = new ResultModel<List<FacadeUserModuleResp>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<FacadeUserModule>("api/Login/GetUserModule", data);

                if (result.IsSuccessStatusCode)
                {

                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<FacadeUserModuleResp>>>();

                    if (respBody.isSuccess == true)
                    {
                        res.Data = respBody.Data;

                        res.isSuccess = result.IsSuccessStatusCode;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Fetch Module Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = respBody.Data;
                        // res.Data.token = string.Empty;

                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Fetch Module Failed";

                        actionResult = Ok(respBody);
                    }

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

        [HttpPost("getUserPrivileges")]
        public async Task<IActionResult> getUserPrivileges([FromHeader(Name = "Authorization")] string token, UserPrivileges data)
        {
            ResultModel<UserPrivilegesResp> res = new ResultModel<UserPrivilegesResp>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<UserPrivileges>("api/Login/getUserPrivileges", data);

                if (result.IsSuccessStatusCode)
                {

                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<UserPrivilegesResp>>();

                    if (respBody.isSuccess == true)
                    {
                        res.Data = respBody.Data;

                        res.isSuccess = result.IsSuccessStatusCode;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Fetch Module Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = respBody.Data;
                        // res.Data.token = string.Empty;

                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Fetch Module Failed";

                        actionResult = Ok(respBody);
                    }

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

        [HttpPost("getUserPrivileges2")]
        public async Task<IActionResult> getUserPrivileges2([FromHeader(Name = "Authorization")] string token, List<UserPrivileges> data)
        {
            ResultModel<List<UserPrivilegesResp>> res = new ResultModel<List<UserPrivilegesResp>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<List<UserPrivileges>>("api/Login/getUserPrivileges2", data);

                if (result.IsSuccessStatusCode)
                {

                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<UserPrivilegesResp>>>();

                    if (respBody.isSuccess == true)
                    {
                        res.Data = respBody.Data;

                        res.isSuccess = result.IsSuccessStatusCode;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Fetch Module Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = respBody.Data;
                        // res.Data.token = string.Empty;

                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Fetch Module Failed";

                        actionResult = Ok(respBody);
                    }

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

        [HttpPost("getCompanyLocation")]
        public async Task<IActionResult> getCompanyLocation( Location data)
        {
            ResultModel<List<LocationResp>> res = new ResultModel<List<LocationResp>>();
            IActionResult actionResult = null;

            try
            {
                //var result = await _http.PostAsJsonAsync<Location>("api/Login/getCompanyLocation", data);
                var result = await _http.PostAsJsonAsync<Location>("api/Login/getCompanyLocation", data);

                if (result.IsSuccessStatusCode)
                {

                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<LocationResp>>>();

                    if (respBody.isSuccess == true)
                    {
                        res.Data = respBody.Data;

                        res.isSuccess = result.IsSuccessStatusCode;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Fetch Module Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = respBody.Data;
                        // res.Data.token = string.Empty;

                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Fetch Module Failed";

                        actionResult = Ok(respBody);
                    }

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

        [HttpPost("GetUserCategoryMD")]
        public async Task<IActionResult> GetUserCategoryMD([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<CategoryResponse> res = new ResultModel<CategoryResponse>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var content = new StringContent(string.Empty, Encoding.UTF8, "application/json");
                var result = await _http.PostAsync("api/Login/GetUserCategoryMD", content);

                if (result.IsSuccessStatusCode)
                {

                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CategoryResponse>>();

                    if (respBody.isSuccess == true)
                    {
                        res.Data = respBody.Data;

                        res.isSuccess = result.IsSuccessStatusCode;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Fetch Module Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = respBody.Data;
                        // res.Data.token = string.Empty;

                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Fetch Module Failed";

                        actionResult = Ok(respBody);
                    }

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

        [HttpPost("InsImport")]
        public async Task<IActionResult> InsImport([FromHeader(Name = "Authorization")] string token, QueryModel<ImportData> File)
        {

            ResultModel<QueryModel<ImportData>> res = new ResultModel<QueryModel<ImportData>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportData>>("api/FACADE/InsImport", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportData>>>();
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

        [HttpPost("InsertImportDP")]
        public async Task<IActionResult> InsertImportDP([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDownPayment> File)
        {

            ResultModel<QueryModel<ImportDownPayment>> res = new ResultModel<QueryModel<ImportDownPayment>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDownPayment>>("api/FACADE/InsertImportDP", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDownPayment>>>();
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

        [HttpPost("InsertImportCustomClearance")]
        public async Task<IActionResult> InsertImportCustomClearance([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataCustomClearance> File)
        {

            ResultModel<QueryModel<ImportDataCustomClearance>> res = new ResultModel<QueryModel<ImportDataCustomClearance>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataCustomClearance>>("api/FACADE/InsertImportCustomClearance", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataCustomClearance>>>();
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

        [HttpPost("InsertImportBalance")]
        public async Task<IActionResult> InsertImportBalance([FromHeader(Name = "Authorization")] string token, QueryModel<ImportBalance> File)
        {

            ResultModel<QueryModel<ImportBalance>> res = new ResultModel<QueryModel<ImportBalance>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportBalance>>("api/FACADE/InsertImportBalance", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportBalance>>>();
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

        [HttpPost("InsertSupplierSignature")]
        public async Task<IActionResult> InsertSupplierSignature([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataSupplierSignature> File)
        {

            ResultModel<QueryModel<ImportDataSupplierSignature>> res = new ResultModel<QueryModel<ImportDataSupplierSignature>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataSupplierSignature>>("api/FACADE/InsertSupplierSignature", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataSupplierSignature>>>();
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

        [HttpPost("InsertUserSignature")]
        public async Task<IActionResult> InsertUserSignature([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataUserSignature> File)
        {

            ResultModel<QueryModel<ImportDataUserSignature>> res = new ResultModel<QueryModel<ImportDataUserSignature>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataUserSignature>>("api/FACADE/InsertUserSignature", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataUserSignature>>>();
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

        [HttpPost("InsImportPI")]
        public async Task<IActionResult> InsImportPI([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataPI> File)
        {

            ResultModel<QueryModel<ImportDataPI>> res = new ResultModel<QueryModel<ImportDataPI>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataPI>>("api/FACADE/InsImportPI", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataPI>>>();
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

        [HttpPost("InsImportPO")]
        public async Task<IActionResult> InsImportPO([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataPO> File)
        {

            ResultModel<QueryModel<ImportDataPO>> res = new ResultModel<QueryModel<ImportDataPO>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataPO>>("api/FACADE/InsImportPO", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataPO>>>();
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

        [HttpGet("GetImportHeader/{status}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportHeader([FromHeader(Name = "Authorization")] string token, string status, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeader>> res = new ResultModel<List<ImportHeader>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeader>>>($"api/FACADE/GetImportHeader/{status}/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportTotalRow/{status}/{Filter}")]
        public async Task<IActionResult> GetImportTotalRow([FromHeader(Name = "Authorization")] string token, string status, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetImportTotalRow/{status}/{Filter}");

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

        [HttpGet("GetImportPITotalRow/{status}/{Filter}")]
        public async Task<IActionResult> GetImportPITotalRow([FromHeader(Name = "Authorization")] string token, string status, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetImportPITotalRow/{status}/{Filter}");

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

        [HttpGet("GetImportPOTotalRow/{status}/{Filter}")]
        public async Task<IActionResult> GetImportPOTotalRow([FromHeader(Name = "Authorization")] string token, string status, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetImportPOTotalRow/{status}/{Filter}");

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

        [HttpGet("GetImportProgress/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportProgress([FromHeader(Name = "Authorization")] string token, string PageNumber, string Filter)
        {
            ResultModel<List<ImportDataProgress>> res = new ResultModel<List<ImportDataProgress>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataProgress>>>($"api/FACADE/GetImportProgress/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportProgressTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportProgressTotalRow([FromHeader(Name = "Authorization")] string token, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetImportProgressTotalRow/{Filter}");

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

        [HttpGet("GetImportMasterCustomClearance")]
        public async Task<IActionResult> GetImportMasterCustomClearance([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<ImportMaster>> res = new ResultModel<List<ImportMaster>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMaster>>>($"api/FACADE/GetImportMasterCustomClearance");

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

        [HttpGet("GetImportDetail/{id}")]
        public async Task<IActionResult> GetImportDetail([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<ImportData> res = new ResultModel<ImportData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportData>>($"api/FACADE/GetImportDetail/{id}");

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

        [HttpGet("GetImportDetailByIdCode/{id}")]
        public async Task<IActionResult> GetImportDetailByIdCode([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<ImportData> res = new ResultModel<ImportData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportData>>($"api/FACADE/GetImportDetailByIdCode/{id}");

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

        [HttpPost("EditImportHeaderStatus")]
        public async Task<IActionResult> EditImportHeaderStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ImportHeader> data)
        {

            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>("api/FACADE/EditImportHeaderStatus", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeader>>>();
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

        [HttpPost("EditImportHeaderStatusDP")]
        public async Task<IActionResult> EditImportHeaderStatusDP([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDownPayment> data)
        {

            ResultModel<QueryModel<ImportDownPayment>> res = new ResultModel<QueryModel<ImportDownPayment>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDownPayment>>("api/FACADE/EditImportHeaderStatusDP", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDownPayment>>>();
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

        [HttpPost("EditImportHeaderStatusCustomClearance")]
        public async Task<IActionResult> EditImportHeaderStatusCustomClearance([FromHeader(Name = "Authorization")] string token, QueryModel<ImportCustomClearance> data)
        {

            ResultModel<QueryModel<ImportCustomClearance>> res = new ResultModel<QueryModel<ImportCustomClearance>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportCustomClearance>>("api/FACADE/EditImportHeaderStatusCustomClearance", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportCustomClearance>>>();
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

        [HttpPost("EditImportHeaderStatusBalanace")]
        public async Task<IActionResult> EditImportHeaderStatusBalanace([FromHeader(Name = "Authorization")] string token, QueryModel<ImportBalance> data)
        {

            ResultModel<QueryModel<ImportBalance>> res = new ResultModel<QueryModel<ImportBalance>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportBalance>>("api/FACADE/EditImportHeaderStatusBalanace", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportBalance>>>();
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

        [HttpPost("EditImportHeaderFinanceDate")]
        public async Task<IActionResult> EditImportHeaderFinanceDate([FromHeader(Name = "Authorization")] string token, QueryModel<ImportHeader> data)
        {

            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>("api/FACADE/EditImportHeaderFinanceDate", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeader>>>();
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

        [HttpPost("EditImportHeaderPayment")]
        public async Task<IActionResult> EditImportHeaderPayment([FromHeader(Name = "Authorization")] string token, QueryModel<ImportHeader> data)
        {
            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>("api/FACADE/EditImportHeaderPayment", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeader>>>();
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

        [HttpPost("EditImportHeaderETDETA")]
        public async Task<IActionResult> EditImportHeaderETDETA([FromHeader(Name = "Authorization")] string token, QueryModel<ImportHeader> data)
        {

            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>("api/FACADE/EditImportHeaderETDETA", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeader>>>();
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

        [HttpGet("GetItemCubage/{id}")]
        public async Task<IActionResult> GetItemCubage([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<decimal> res = new ResultModel<decimal>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<decimal>>($"api/FACADE/GetItemCubage/{id}");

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
                    res.Data = 0;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = 0;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportTracking/{id}")]
        public async Task<IActionResult> GetImportTracking([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/FACADE/GetImportTracking/{id}");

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

        [HttpGet("GetImportDashboard")]
        public async Task<IActionResult> GetImportDashboard([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<ImportDashboard> res = new ResultModel<ImportDashboard>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDashboard>>($"api/FACADE/GetImportDashboard");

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

        [HttpGet("QuotationNonCeramic/{id}")]
        public async Task<IActionResult> QuotationNonCeramic([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/FACADE/QuotationNonCeramic/{id}");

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

        [HttpGet("QuotationCeramic/{id}")]
        public async Task<IActionResult> QuotationCeramic([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/FACADE/QuotationCeramic/{id}");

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

        [HttpPost("EditQtyRevise")]
        public async Task<IActionResult> EditQtyRevise([FromHeader(Name = "Authorization")] string token, QueryModel<ImportData> data)
        {

            ResultModel<QueryModel<ImportData>> res = new ResultModel<QueryModel<ImportData>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportData>>("api/FACADE/EditQtyRevise", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportData>>>();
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

        [HttpGet("GetImportDP/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportDP([FromHeader(Name = "Authorization")] string token, string PageNumber, string Filter)
        {
            ResultModel<List<ImportDownPayment>> res = new ResultModel<List<ImportDownPayment>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDownPayment>>>($"api/FACADE/GetImportDP/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportDPTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportDPTotalRow([FromHeader(Name = "Authorization")] string token, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetImportDPTotalRow/{Filter}");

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

        [HttpGet("GetImportClearanceHeader/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportClearanceHeader([FromHeader(Name = "Authorization")] string token, string PageNumber, string Filter)
        {
            ResultModel<List<ImportCustomClearance>> res = new ResultModel<List<ImportCustomClearance>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportCustomClearance>>>($"api/FACADE/GetImportClearanceHeader/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportClearanceHeaderTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportClearanceHeaderTotalRow([FromHeader(Name = "Authorization")] string token, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetImportClearanceHeaderTotalRow/{Filter}");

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

        [HttpGet("GetImportClearanceDetail/{id}")]
        public async Task<IActionResult> GetImportClearanceDetail([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<ImportDataCustomClearance> res = new ResultModel<ImportDataCustomClearance>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataCustomClearance>>($"api/FACADE/GetImportClearanceDetail/{id}");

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

        [HttpGet("GetImportBalance/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportBalance([FromHeader(Name = "Authorization")] string token, string PageNumber, string Filter)
        {
            ResultModel<List<ImportBalance>> res = new ResultModel<List<ImportBalance>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportBalance>>>($"api/FACADE/GetImportBalance/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportBalanceTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportBalanceTotalRow([FromHeader(Name = "Authorization")] string token, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetImportBalanceTotalRow/{Filter}");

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

        [HttpGet("GetImportPIHeader/{id}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportPIHeader([FromHeader(Name = "Authorization")] string token, string id, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/FACADE/GetImportPIHeader/{id}/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportOutstandingBalance/{Type}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingBalance([FromHeader(Name = "Authorization")] string token, string Type, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/FACADE/GetImportOutstandingBalance/{Type}/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportOutstandingBalanceTotalRow/{Type}/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingBalanceTotalRow([FromHeader(Name = "Authorization")] string token, string Type, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetImportOutstandingBalanceTotalRow/{Type}/{Filter}");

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

        [HttpGet("GetImportOutstandingClearance/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingClearance([FromHeader(Name = "Authorization")] string token, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/FACADE/GetImportOutstandingClearance/{PageNumber}/{Filter}");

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

        [HttpGet("GetClearanceTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingClearanceTotalRow([FromHeader(Name = "Authorization")] string token, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetImportOutstandingClearanceTotalRow/{Filter}");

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

        [HttpGet("GetImportOutstandingDownPayment/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingDownPayment([FromHeader(Name = "Authorization")] string token, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/FACADE/GetImportOutstandingDownPayment/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportOutstandingDownPaymentTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingDownPaymentTotalRow([FromHeader(Name = "Authorization")] string token, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetImportOutstandingDownPaymentTotalRow/{Filter}");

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

        [HttpGet("GetImportTotalDP/{id}")]
        public async Task<IActionResult> GetImportTotalDP([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<ImportDownPayment> res = new ResultModel<ImportDownPayment>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDownPayment>>($"api/FACADE/GetImportTotalDP/{id}");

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

        [HttpGet("GetImportDetailPIByIdCode/{id}")]
        public async Task<IActionResult> GetImportDetailPIByIdCode([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<ImportDataPI> res = new ResultModel<ImportDataPI>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataPI>>($"api/FACADE/GetImportDetailPIByIdCode/{id}");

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

        [HttpGet("GetImportPOHeader/{id}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportPOHeader([FromHeader(Name = "Authorization")] string token, string id, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPO>> res = new ResultModel<List<ImportHeaderPO>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPO>>>($"api/FACADE/GetImportPOHeader/{id}/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportPIDetail/{id}")]
        public async Task<IActionResult> GetImportPIDetail([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<ImportDataPI> res = new ResultModel<ImportDataPI>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataPI>>($"api/FACADE/GetImportPIDetail/{id}");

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

        [HttpGet("GetImportPODetail/{id}")]
        public async Task<IActionResult> GetImportPODetail([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<ImportDataPO> res = new ResultModel<ImportDataPO>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataPO>>($"api/FACADE/GetImportPODetail/{id}");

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

        [HttpGet("GetImportTrackingPI/{id}")]
        public async Task<IActionResult> GetImportTrackingPI([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/FACADE/GetImportTrackingPI/{id}");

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

        [HttpGet("GetImportTrackingPO/{id}")]
        public async Task<IActionResult> GetImportTrackingPO([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/FACADE/GetImportTrackingPO/{id}");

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

        [HttpGet("GetImportTrackingDP/{id}")]
        public async Task<IActionResult> GetImportTrackingDP([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/FACADE/GetImportTrackingDP/{id}");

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

        [HttpGet("GetImportTrackingBalance/{id}")]
        public async Task<IActionResult> GetImportTrackingBalance([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/FACADE/GetImportTrackingBalance/{id}");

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

        [HttpGet("GetImportTrackingClearance/{id}")]
        public async Task<IActionResult> GetImportTrackingClearance([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/FACADE/GetImportTrackingClearance/{id}");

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

        [HttpPost("EditImportHeaderStatusPI")]
        public async Task<IActionResult> EditImportHeaderStatusPI([FromHeader(Name = "Authorization")] string token, QueryModel<ImportHeaderPI> data)
        {

            ResultModel<QueryModel<ImportHeaderPI>> res = new ResultModel<QueryModel<ImportHeaderPI>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderPI>>("api/FACADE/EditImportHeaderStatusPI", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeaderPI>>>();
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

        [HttpPost("EditImportHeaderStatusPO")]
        public async Task<IActionResult> EditImportHeaderStatusPO([FromHeader(Name = "Authorization")] string token, QueryModel<ImportHeaderPO> data)
        {

            ResultModel<QueryModel<ImportHeaderPO>> res = new ResultModel<QueryModel<ImportHeaderPO>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderPO>>("api/FACADE/EditImportHeaderStatusPO", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeaderPO>>>();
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

        [HttpGet("GetImportPIHeaderStatus/{id}")]
        public async Task<IActionResult> GetImportPIHeaderStatus([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/FACADE/GetImportPIHeaderStatus/{id}");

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

        [HttpGet("GetImportPOHeaderStatus/{id}")]
        public async Task<IActionResult> GetImportPOHeaderStatus([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<List<ImportHeaderPO>> res = new ResultModel<List<ImportHeaderPO>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPO>>>($"api/FACADE/GetImportPOHeaderStatus/{id}");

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

        [HttpGet("GetImportFile/{FileName}")]
        public async Task<IActionResult> GetImportFile([FromHeader(Name = "Authorization")] string token, string FileName)
        {
            ResultModel<List<StreamData>> res = new ResultModel<List<StreamData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<StreamData>>>($"api/FACADE/GetImportFile/{FileName}");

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

        [HttpGet("GetImportPIFile/{FileName}")]
        public async Task<IActionResult> GetImportPIFile([FromHeader(Name = "Authorization")] string token, string FileName)
        {
            ResultModel<List<StreamData>> res = new ResultModel<List<StreamData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<StreamData>>>($"api/FACADE/GetImportPIFile/{FileName}");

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

        [HttpGet("GetImportPOFile/{FileName}")]
        public async Task<IActionResult> GetImportPOFile([FromHeader(Name = "Authorization")] string token, string FileName)
        {
            ResultModel<List<StreamData>> res = new ResultModel<List<StreamData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<StreamData>>>($"api/FACADE/GetImportPOFile/{FileName}");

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

        [HttpGet("GetImportFileById/{IdFile}")]
        public async Task<IActionResult> GetImportFileById([FromHeader(Name = "Authorization")] string token, string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/FACADE/GetImportFileById/{IdFile}");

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

        [HttpGet("GetImportFilePIById/{IdFile}")]
        public async Task<IActionResult> GetImportFilePIById([FromHeader(Name = "Authorization")] string token, string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/FACADE/GetImportFilePIById/{IdFile}");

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

        [HttpGet("GetImportFilePOById/{IdFile}")]
        public async Task<IActionResult> GetImportFilePOById([FromHeader(Name = "Authorization")] string token, string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/FACADE/GetImportFilePOById/{IdFile}");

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

        [HttpGet("GetImportFilePIById/{IdFile}/{IdVendor}/{IdHeader}")]
        public async Task<IActionResult> GetImportFilePIById([FromHeader(Name = "Authorization")] string token, string IdFile, string IdVendor, string IdHeader)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/FACADE/GetImportFilePIById/{IdFile}/{IdVendor}/{IdHeader}");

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

        [HttpGet("GetVendorSignature/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetVendorSignature([FromHeader(Name = "Authorization")] string token, string PageNumber, string Filter)
        {
            ResultModel<List<ImportDataSupplierSignature>> res = new ResultModel<List<ImportDataSupplierSignature>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataSupplierSignature>>>($"api/FACADE/GetVendorSignature/{PageNumber}/{Filter}");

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

        [HttpGet("GetVendorSignatureTotalRow/{Filter}")]
        public async Task<IActionResult> GetVendorSignatureTotalRow([FromHeader(Name = "Authorization")] string token, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetVendorSignatureTotalRow/{Filter}");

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

        [HttpGet("GetUserSignature/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetUserSignature([FromHeader(Name = "Authorization")] string token, string PageNumber, string Filter)
        {
            ResultModel<List<ImportDataUserSignature>> res = new ResultModel<List<ImportDataUserSignature>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataUserSignature>>>($"api/FACADE/GetUserSignature/{PageNumber}/{Filter}");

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

        [HttpGet("GetUserSignatureTotalRow/{Filter}")]
        public async Task<IActionResult> GetUserSignatureTotalRow([FromHeader(Name = "Authorization")] string token, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/FACADE/GetUserSignatureTotalRow/{Filter}");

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

        [HttpGet("GetVendorSignatureById/{IdVendor}")]
        public async Task<IActionResult> GetVendorSignatureById([FromHeader(Name = "Authorization")] string token, string IdVendor)
        {
            ResultModel<List<ImportDataSupplierSignature>> res = new ResultModel<List<ImportDataSupplierSignature>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataSupplierSignature>>>($"api/FACADE/GetVendorSignatureById/{IdVendor}");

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

        [HttpPost("EditMasterVendorSignature")]
        public async Task<IActionResult> EditMasterVendorSignature([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataSupplierSignature> data)
        {

            ResultModel<QueryModel<ImportDataSupplierSignature>> res = new ResultModel<QueryModel<ImportDataSupplierSignature>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataSupplierSignature>>("api/FACADE/EditMasterVendorSignature", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataSupplierSignature>>>();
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

        [HttpPost("EditMasterUserSignature")]
        public async Task<IActionResult> EditMasterUserSignature([FromHeader(Name = "Authorization")] string token, QueryModel<ImportDataUserSignature> data)
        {

            ResultModel<QueryModel<ImportDataUserSignature>> res = new ResultModel<QueryModel<ImportDataUserSignature>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataUserSignature>>("api/FACADE/EditMasterUserSignature", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataUserSignature>>>();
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

        [HttpGet("GetImportUploadPO/{id}")]
        public async Task<IActionResult> GetImportUploadPO([FromHeader(Name = "Authorization")] string token, string id)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/FACADE/GetImportUploadPO/{id}");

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

        [HttpGet("GetImportProgressExport/{idCategory}")]
        public async Task<IActionResult> GetImportProgressExport([FromHeader(Name = "Authorization")] string token, string idCategory)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/FACADE/GetImportProgressExport/{idCategory}");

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

    }

}

using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using SCFacade.Models;
using SCFacade.Models.PurchaseImport;
using SCFacade.Models.DbModel;
using System.Net.Http.Json;
using SCFacade.Models.Stream;
using System.Threading.Tasks;
using SCFacade.Services;
using Microsoft.AspNetCore.Identity;
using System.Threading;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using SCFacade.Models.Login;
//using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;
using SCFacade.MainModel;
//using Blazored.SessionStorage;


namespace SCFacade.Controllers
{
    [Route("api/Login")]
    [ApiController]
    public class LoginController : Controller
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _httpAccessor;
        private readonly string _smsApi, _frameworkApi;
        private readonly int _appId;
        private readonly string _Key;
        private readonly string _Issuer;
        private readonly string _Audience;
        //private ISyncSessionStorageService sessionStorage;

        public LoginController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _smsApi = config.GetValue<string>("ConnectionStrings:SmsApi");
            _frameworkApi = config.GetValue<string>("ConnectionStrings:FrameworkApi");
            _appId = config.GetValue<int>("AppIdentity:ID");
            _Key = config.GetValue<string>("Auth:Key");
            _Issuer = config.GetValue<string>("Auth:Issuer");
            _Audience = config.GetValue<string>("Auth:Audience");
        }

        [HttpPost("Authenticate")]
        public async Task<IActionResult> Authenticate(FacadeLogin data)
        {
            ResultModel<FacadeLoginResponse> res = new ResultModel<FacadeLoginResponse>();
            IActionResult actionResult = null;
           

            try
            {
                data.fromApplicationId = _appId;
                data.companyId = 1;


                _http.BaseAddress = new Uri(_smsApi);
                var result = await _http.PostAsJsonAsync<FacadeLogin>("Api/Login/AuthenticatebyUserNamePassword", data);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<FacadeLoginResponse>();

                    if (respBody.token != string.Empty)
                    {

                        res.Data = respBody;

                        res.isSuccess = result.IsSuccessStatusCode;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Login Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = null;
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
        [Authorize]
        public async Task<IActionResult> getModuleToITFacade([FromHeader(Name = "Authorization")] string token, FacadeUserModule data)
        {
            ResultModel<List<FacadeUserModuleResp>> res = new ResultModel<List<FacadeUserModuleResp>>();
            IActionResult actionResult = null;

            try
            {
                _http.BaseAddress = new Uri(_frameworkApi);
                //_http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(token.Split(" ")[0], token.Split(" ")[1]);
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<FacadeUserModule>("Api/Module/GetUserModule", data);

                if (result.IsSuccessStatusCode)
                {

                    var respBody = await result.Content.ReadFromJsonAsync<List<FacadeUserModuleResp>>();

                    if (respBody.Any())
                    {
                        res.Data = respBody;

                        res.isSuccess = result.IsSuccessStatusCode;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Fetch Module Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = respBody;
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
        [Authorize]
        public async Task<IActionResult> getPrivilegesToITFacade([FromHeader(Name = "Authorization")] string token, UserPrivileges data)
        {
            ResultModel<UserPrivilegesResp> res = new ResultModel<UserPrivilegesResp>();
            IActionResult actionResult = null;

            try
            {
                _http.BaseAddress = new Uri(_frameworkApi);
                //_http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(token.Split(" ")[0], token.Split(" ")[1]);
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<UserPrivileges>("Api/Module/UserAuthorize", data);

                if (result.IsSuccessStatusCode)
                {
                    //var x = await result.Content.ReadAsStringAsync();
                    //var c = JsonSerializer.Deserialize<FacadeLoginResponse>(x, new JsonSerializerOptions() { PropertyNameCaseInsensitive=true });

                    var respBody = await result.Content.ReadFromJsonAsync<UserPrivilegesResp>();

                    if (respBody.privileges.Any())
                    {
                        res.Data = respBody;

                        res.isSuccess = result.IsSuccessStatusCode;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Fetch Privileges Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = respBody;
                        // res.Data.token = string.Empty;

                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "No Privileges Available";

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
        public async Task<IActionResult> getCompanyLocation(Location data)
        {
            ResultModel<List<LocationResp>> res = new ResultModel<List<LocationResp>>();
            IActionResult actionResult = null;

            try
            {
                //data.ipClient = _httpAccessor.HttpContext.Connection.RemoteIpAddress.ToString();

                _http.BaseAddress = new Uri(_frameworkApi);
                var result = await _http.PostAsJsonAsync<Location>("Api/Company/GetLocations", data);

                if (result.IsSuccessStatusCode)
                {
                    //var x = await result.Content.ReadAsStringAsync();
                    //var c = JsonSerializer.Deserialize<FacadeLoginResponse>(x, new JsonSerializerOptions() { PropertyNameCaseInsensitive=true });

                    var respBody = await result.Content.ReadFromJsonAsync<List<LocationResp>>();

                    if (respBody.Any())
                    {
                        res.Data = respBody;

                        res.isSuccess = result.IsSuccessStatusCode;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Fetch Location Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = respBody;
                        // res.Data.token = string.Empty;

                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Fetch Location Failed";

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
                var response = await _http.PostAsync(_frameworkApi + "api/User", content);

                if (response.IsSuccessStatusCode)
                {
                    var respBody = await response.Content.ReadFromJsonAsync<CategoryResponse>();

                    if (respBody != null)
                    {
                        res.Data = respBody;

                        res.isSuccess = true;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "Fetch User Category Success";

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = respBody;
                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Fetch User Category Failed";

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


    }
}

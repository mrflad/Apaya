using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Login;
using System.Net.Http.Json;
using System.Text;

namespace SupplyChainApplication.Client.Services.LoginServices
{
    public class LoginServices : ILoginServices
    {
        private readonly HttpClient _http;

        public LoginServices(HttpClient http)
        {
            _http = http;
        }

        //public ActiveUser? activeUser { get; set; } = new();
        //public List<FacadeUserModuleResp>? moduleList { get; set; } = new();

        public ActiveUser? activeUser { get; set; }
        public List<FacadeUserModuleResp>? moduleList { get; set; }

        public List<ModuleCategory>? userModuleCategories { get; set; }
        public List<ChildApplication>? childApplications { get; set; }

        public string locationName { get; set; } = string.Empty;

        public List<LocationResp> locationsList { get; set; } = new List<LocationResp>();

        public async Task<ResultModel<FacadeLoginResponse>> smsApiFacadeLogin(FacadeLogin data)
        {
            ResultModel<FacadeLoginResponse> res = new ResultModel<FacadeLoginResponse>();

            try
            {
                var result = await _http.PostAsJsonAsync<FacadeLogin>($"api/ToFacade/Authenticate", data);


                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<FacadeLoginResponse>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<List<FacadeUserModuleResp>>> frameworkApiFacadeModule(FacadeUserModule data, string token)
        {
            ResultModel<List<FacadeUserModuleResp>> resData = new ResultModel<List<FacadeUserModuleResp>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<FacadeUserModule>("api/ToFacade/getUserModule", data);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<FacadeUserModuleResp>>>();

                    if (respBody.isSuccess)
                    {
                        resData.Data = respBody.Data;
                        resData.isSuccess = respBody.isSuccess;
                        resData.ErrorCode = respBody.ErrorCode;
                        resData.ErrorMessage = respBody.ErrorMessage;
                    }
                    else
                    {
                        resData.Data = respBody.Data;
                        resData.isSuccess = respBody.isSuccess;
                        resData.ErrorCode = respBody.ErrorCode;
                        resData.ErrorMessage = respBody.ErrorMessage;
                    }

                }
            }
            catch (Exception ex)
            {
                resData.Data = null;
                resData.isSuccess = false;
                resData.ErrorCode = "99";
                resData.ErrorMessage = ex.Message;
            }

            return resData;

        }

        public async Task<ResultModel<UserPrivilegesResp>> frameworkApiFacadePrivilege(UserPrivileges data, string token)
        {
            ResultModel<UserPrivilegesResp> resData = new ResultModel<UserPrivilegesResp>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<UserPrivileges>("api/ToFacade/getUserPrivileges", data);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<UserPrivilegesResp>>();

                    if (respBody.isSuccess)
                    {
                        resData.Data = respBody.Data;
                        resData.isSuccess = respBody.isSuccess;
                        resData.ErrorCode = respBody.ErrorCode;
                        resData.ErrorMessage = respBody.ErrorMessage;
                    }
                    else
                    {
                        resData.Data = respBody.Data;
                        resData.isSuccess = respBody.isSuccess;
                        resData.ErrorCode = respBody.ErrorCode;
                        resData.ErrorMessage = respBody.ErrorMessage;
                    }

                }
            }
            catch (Exception ex)
            {
                resData.Data = null;
                resData.isSuccess = false;
                resData.ErrorCode = "99";
                resData.ErrorMessage = ex.Message;
            }

            return resData;

        }

        public async Task<ResultModel<List<UserPrivilegesResp>>> frameworkApiFacadePrivilege2(List<UserPrivileges> data, string token)
        {
            ResultModel<List<UserPrivilegesResp>> resData = new ResultModel<List<UserPrivilegesResp>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<List<UserPrivileges>>("api/ToFacade/getUserPrivileges2", data);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<UserPrivilegesResp>>>();

                    if (respBody.isSuccess)
                    {
                        resData.Data = respBody.Data;
                        resData.isSuccess = respBody.isSuccess;
                        resData.ErrorCode = respBody.ErrorCode;
                        resData.ErrorMessage = respBody.ErrorMessage;
                    }
                    else
                    {
                        resData.Data = respBody.Data;
                        resData.isSuccess = respBody.isSuccess;
                        resData.ErrorCode = respBody.ErrorCode;
                        resData.ErrorMessage = respBody.ErrorMessage;
                    }

                }
            }
            catch (Exception ex)
            {
                resData.Data = null;
                resData.isSuccess = false;
                resData.ErrorCode = "99";
                resData.ErrorMessage = ex.Message;
            }

            return resData;

        }

        public async Task<ResultModel<List<LocationResp>>> getCompanyLocation(Location data)
        {
            ResultModel<List<LocationResp>> resData = new ResultModel<List<LocationResp>>();

            try
            {
                var result = await _http.PostAsJsonAsync<Location>("api/ToFacade/getCompanyLocation", data);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<LocationResp>>>();

                    if (respBody.isSuccess)
                    {
                        resData.Data = respBody.Data;
                        resData.isSuccess = respBody.isSuccess;
                        resData.ErrorCode = respBody.ErrorCode;
                        resData.ErrorMessage = respBody.ErrorMessage;
                    }
                    else
                    {
                        resData.Data = respBody.Data;
                        resData.isSuccess = respBody.isSuccess;
                        resData.ErrorCode = respBody.ErrorCode;
                        resData.ErrorMessage = respBody.ErrorMessage;
                    }

                }
            }
            catch (Exception ex)
            {
                resData.Data = null;
                resData.isSuccess = false;
                resData.ErrorCode = "99";
                resData.ErrorMessage = ex.Message;
            }

            return resData;

        }

        public async Task<ResultModel<CategoryResponse>> GetUserCategoryMD(string token)
        {
            ResultModel<CategoryResponse> resData = new ResultModel<CategoryResponse>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var content = new StringContent(string.Empty, Encoding.UTF8, "application/json");

                var result = await _http.PostAsync("api/ToFacade/GetUserCategoryMD", content);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CategoryResponse>>();

                    if (respBody.isSuccess)
                    {
                        resData.Data = respBody.Data;
                        resData.isSuccess = respBody.isSuccess;
                        resData.ErrorCode = respBody.ErrorCode;
                        resData.ErrorMessage = respBody.ErrorMessage;
                    }
                    else
                    {
                        resData.Data = respBody.Data;
                        resData.isSuccess = respBody.isSuccess;
                        resData.ErrorCode = respBody.ErrorCode;
                        resData.ErrorMessage = respBody.ErrorMessage;
                    }

                }
            }
            catch (Exception ex)
            {
                resData.Data = null;
                resData.isSuccess = false;
                resData.ErrorCode = "99";
                resData.ErrorMessage = ex.Message;
            }

            return resData;

        }


    }
}

using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SupplyChainApplication.Shared.MainModel.Login;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Irony.Parsing;
using SupplyChainApplication.Shared.MainModel;

namespace SupplyChainApplication.Server.Services
{
    public class LoginService
    {
        private FacadeUserModule moduleData = new();
        List<ChildApplication>? childApplications = new();
        List<ModuleCategory> userModuleCategories = new();

        private List<FacadeUserModuleResp> module = new();

        public async Task<ResultModel<List<FacadeUserModuleResp>>> getUserModuleAsync(FacadeLoginResponse Data, HttpClient _http)
        {
            // module
            ResultModel<List<FacadeUserModuleResp>> res = new ResultModel<List<FacadeUserModuleResp>>();
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(Data.token);
            var tokenz = jsonToken as JwtSecurityToken;

            // claims

            string email = tokenz.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email).Value;
            string compLoc = tokenz.Claims.FirstOrDefault(c => c.Type.Equals("CompLoc")).Value;
            string sessionId = tokenz.Claims.FirstOrDefault(c => c.Type.Equals("SessionId")).Value;
            string appV = tokenz.Claims.FirstOrDefault(c => c.Type.Equals("AppV")).Value;


            if (email != "" && email != null)
            {
                moduleData.SoapHeader.sessionid = sessionId;
                moduleData.SoapHeader.macaddress = ""; //
                moduleData.SoapHeader.ipclient = ""; //
                moduleData.SoapHeader.applicationid = Convert.ToInt32(appV); //
                moduleData.SoapHeader.locationid = compLoc.Split("_")[1];
                moduleData.SoapHeader.companyid = Convert.ToInt32(compLoc.Split("_")[0]);
                moduleData.CompanyId = Convert.ToInt32(compLoc.Split("_")[0]);
                moduleData.LocationId = compLoc.Split("_")[1];

                moduleData.ApplicationId = Convert.ToInt32(appV); //
                moduleData.UserName = email.ToLower();

                string locStr = compLoc.Split("_")[1];

                if (locStr.IsNullOrEmpty())
                {
                    moduleData.ModuleTypeId = "CMP";
                }
                else
                {
                    moduleData.ModuleTypeId = "LOC";
                }

                string tkn = Data.token;

                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {tkn}");
                var moduleResp = await _http.PostAsJsonAsync<FacadeUserModule>("api/Login/getUserModule", moduleData);

                if (moduleResp.IsSuccessStatusCode)
                {
                    var respBody = await moduleResp.Content.ReadFromJsonAsync<ResultModel<List<FacadeUserModuleResp>>>();

                    if (respBody.isSuccess)
                    {
                        res.Data = respBody.Data;
                        res.isSuccess = respBody.isSuccess;
                        res.ErrorCode = respBody.ErrorCode;
                        res.ErrorMessage = respBody.ErrorMessage;
                    }
                    else
                    {
                        res.Data = respBody.Data;
                        res.isSuccess = respBody.isSuccess;
                        res.ErrorCode = respBody.ErrorCode;
                        res.ErrorMessage = respBody.ErrorMessage;
                    }
                }

            }
            return res;
        }

    }
}

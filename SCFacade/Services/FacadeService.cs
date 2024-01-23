using System.Net.NetworkInformation;
using System.Reflection;
using static System.Net.WebRequestMethods;
using SCFacade.Models;
using SCFacade.Models.PurchaseImport;
using SCFacade.Models.DbModel;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SCFacade.Services
{
    public class FacadeService
    {
        public bool CheckVendor(HttpClient _http, string id)
        {
            var result =  _http.GetFromJsonAsync<ResultModel<bool>>($"api/BR/CheckVendor/{id}");
            return result.Result.Data;
        }

        public bool CheckSite(HttpClient _http, string id)
        {
            var result =  _http.GetFromJsonAsync<ResultModel<bool>>($"api/BR/CheckSite/{id}");
            return result.Result.Data;
        }

        public bool CheckCategory(HttpClient _http, string id)
        {
            var result =  _http.GetFromJsonAsync<ResultModel<bool>>($"api/BR/CheckCategory/{id}");
            return result.Result.Data;
        }

        public async Task<Dictionary<string,bool>> CheckItem(HttpClient _http, string id)
        {
            Dictionary<string, bool> dataResult = new Dictionary<string, bool>();
            try
            {
                if (id == "SAMPLE")
                {
                    dataResult.Add(id, true);
                }
                else
                {
                    var result = await _http.GetFromJsonAsync<ResultModel<bool>>($"api/BR/CheckItem/{id}");
                    dataResult.Add(id, result.Data);
                }

            }
            catch (Exception ex) 
            {
                ex.Message.ToString();
            }

            return dataResult;

        //var result = await  _http.GetFromJsonAsync<ResultModel<bool>>($"api/BR/CheckItem/{id}");
        //return result.Data;
        }

        public ClaimsPrincipal ValidateToken(string jwtToken, string _audience, string _issuer, string IssuerSigningKey)
        {
            IdentityModelEventSource.ShowPII = true;

            SecurityToken validatedToken;
            TokenValidationParameters validationParameters = new TokenValidationParameters();

            validationParameters.ValidateLifetime = true;

            validationParameters.ValidAudience = _audience.ToLower();
            validationParameters.ValidIssuer = _issuer.ToLower();
            validationParameters.IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(IssuerSigningKey));

            ClaimsPrincipal principal = new JwtSecurityTokenHandler().ValidateToken(jwtToken, validationParameters, out validatedToken);


            return principal;
        }


    }
}

using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Login;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Location = SupplyChainApplication.Shared.MainModel.Location;

namespace SupplyChainApplication.Client.Pages.LoginPages
{
    public partial class Login : ComponentBase
    {
        [Parameter]
        public string PreviousUrl { get; set; }


        private FacadeUserModule moduleData = new();
        private LoginUser user { get; set; } = new LoginUser();
        private FacadeLogin loginData = new FacadeLogin();
        private Location location = new();
       
        
        private bool isLoading = false;
        public string? alertMessage = null;

        private IJSObjectReference _jsModule;

        protected override async Task OnInitializedAsync()
        {
            PreviousUrl = navigate.Uri;
            isLoading = true;
            _jsModule = await JS.InvokeAsync<IJSObjectReference>("import", "./Pages/LoginPages/Login.razor.js");
           
            getLocationsByCompany();

            loginService.activeUser = new ActiveUser();
            loginService.moduleList = new List<FacadeUserModuleResp>();
            loginService.userModuleCategories = new List<ModuleCategory>();
            loginService.childApplications = new List<ChildApplication>();

            isLoading = false;
            StateHasChanged();

        }
        private async Task checkLogin()
        {

            isLoading = true;

            loginService.activeUser.token = "";
            loginService.activeUser.userName = "";
            loginService.activeUser.company = "";
            loginService.activeUser.location = "";
            loginService.activeUser.sessionId = "";
            loginService.activeUser.appV = 0;

            loginData.userName = user.userName;
            loginData.password = user.password;
            loginData.companyId = user.companyId;
            loginData.locationId = user.locationId;
            loginData.fromApplicationId = 0;
            loginData.fromApplicationSession = "";
            loginData.ipClient = "";
            loginData.macAddress = "";

            await facadeLogin(loginData);

        }

        private async Task facadeLogin(FacadeLogin data)
        {
            try
            {
                var dt = await loginService.smsApiFacadeLogin(data);

                if (dt.isSuccess)
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadToken(dt.Data.token);
                    var tokenz = jsonToken as JwtSecurityToken;

                    // claims

                    string email = tokenz.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email).Value;
                    string compLoc = tokenz.Claims.FirstOrDefault(c => c.Type.Equals("CompLoc")).Value;
                    string sessionId = tokenz.Claims.FirstOrDefault(c => c.Type.Equals("SessionId")).Value;
                    string appV = tokenz.Claims.FirstOrDefault(c => c.Type.Equals("AppV")).Value;

                    loginService.activeUser.token = dt.Data.token;
                    loginService.activeUser.userName = email.ToLower();
                    loginService.activeUser.company = compLoc.Split("_")[0];
                    loginService.activeUser.location = compLoc.Split("_")[1];
                    loginService.activeUser.sessionId = sessionId;
                    loginService.activeUser.appV = Convert.ToInt32(appV);

                    sessionStorage.SetItem("token", dt.Data.token);
                    sessionStorage.SetItem("userName", email.ToLower());
                    sessionStorage.SetItem("CompLoc", compLoc);
                    sessionStorage.SetItem("SessionId", sessionId);
                    sessionStorage.SetItem("AppV", appV);

                    if (PreviousUrl.Contains("/outstandingMD/detail/"))
                    {
                        navigate.NavigateTo(PreviousUrl);
                    }
                    else
                    {
                        navigate.NavigateTo("/Index");
                    }
                    
                    StateHasChanged();
                }
                else
                {
                    isLoading = false;

                    user.userName = "";
                    user.password = "";
                    user.companyId = 0;
                    user.locationId = "99999";
                    alertMessage = "Login Failed ! Please Try Again.!";
                    StateHasChanged();

                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
                isLoading = false;
                StateHasChanged();
                throw ;
              
            }
            StateHasChanged();
        }

        private async void getLocationsByCompany()
        {
            try
            {
                user.companyId = 1;

                location.Condition = $"a.CompanyId=1";
                location.PageIndex = 1;
                location.PageSize = 100;
                location.FieldOrder = "a.CompanyId";
                location.MethodOrder = "ASC";

                var res = await loginService.getCompanyLocation(location);

                if (res.isSuccess)
                {
                    user.locationId = "99999";
                    loginService.locationsList = res.Data;
                }
                else
                {
                    user.locationId = "99999";
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Fetch Data Location Failed ! Please Refresh your page and Relogin");
                    //alertMessage = "Fetch Data Location Failed ! Please Refresh your page and Relogin";
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async void Clear()
        {
            user.userName = "";
            user.password = "";
            user.companyId = 0;
            user.locationId = "99999";
            alertMessage = null;
            StateHasChanged();
        }

    }
}

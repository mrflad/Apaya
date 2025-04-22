using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Shrinkage;
using SupplyChainApplication.Client.Services.Shrinkage;

namespace SupplyChainApplication.Client.Pages.Shrinkage
{
    public partial class MasterDCLog : ComponentBase
    {
        public List<ShrinkageMasterDCLog> FileResult = new List<ShrinkageMasterDCLog>();

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();


        public string? alertMessage;
        public bool showModal = false;
        private bool isLoading = false;
        string Remark = string.Empty;
        string searchText = "";
        IJSObjectReference _jsModule;

        string DCLogName = string.Empty;

        List<ShrinkageMasterDCLog> FilteredSites => string.IsNullOrWhiteSpace(searchText) ? FileResult : FileResult.Where(s => s.DCLogName.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ImportTrackingV2/DetailProformaInvoice.razor.js");
             await GetPriv();
            //fuelStockPageActive = 1;
            //await GetCrossDockHeaderTotalRow("");
            //await LoadData(fuelStockPageActive, "");
            await LoadData();
            isLoading = false;
        }

        private async Task GetPriv()
        {
            try
            {
                if (!loginService.activeUser.userPrivileges.IsNullOrEmpty())
                {
                    loginService.activeUser.userPrivileges.Clear();
                }


                if (sessionStorage.ContainKey("PagePrivileges"))
                    sessionStorage.RemoveItem("PagePrivileges");

                string tkn = sessionStorage.GetItem<string>("token");

                if (sessionStorage.ContainKey("userName"))
                {
                    int moduleid = 0;
                    if (loginService.moduleList.Count != 0)
                    {
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/ShrinkageMasterDCLog")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/ShrinkageMasterDCLog")).moduleId);
                            }
                        }
                    }

                    privilegeDataParam.moduleId = moduleid;
                    privilegeDataParam.UserName = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam = new();
                    privilegeDataParam.userLocationParam.SessionId = sessionStorage.GetItem<string>("SessionId");
                    privilegeDataParam.userLocationParam.MacAddress = "";
                    privilegeDataParam.userLocationParam.IpClient = "";
                    privilegeDataParam.userLocationParam.ApplicationId = Convert.ToInt32(sessionStorage.GetItem<string>("AppV"));
                    privilegeDataParam.userLocationParam.LocationId = sessionStorage.GetItem<string>("CompLoc").Split("_")[1];
                    privilegeDataParam.userLocationParam.Name = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam.CompanyId = Convert.ToInt32(sessionStorage.GetItem<string>("CompLoc").Split("_")[0]);
                    privilegeDataParam.userLocationParam.PageIndex = 1;
                    privilegeDataParam.userLocationParam.PageSize = 100;
                    privilegeDataParam.privileges = new();
                }

                var res = await loginService.frameworkApiFacadePrivilege(privilegeDataParam, tkn);

                userPriv.Clear();

                if (res.isSuccess)
                {
                    if (res.Data.privileges.Any())
                    {
                        foreach (var priv in res.Data.privileges)
                        {
                            userPriv.Add(priv.privilegeId);
                        }
                    }

                    sessionStorage.SetItem("PagePrivileges", userPriv);

                    loginService.activeUser.userPrivileges = userPriv;
                    sessionStorage.RemoveItem("ModuleId");

                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async Task LoadData()
        {
            FileResult.Clear();

            QueryModel<ShrinkageMasterDCLog> ShrinkageMasterDalkot = new QueryModel<ShrinkageMasterDCLog>();
            ShrinkageMasterDalkot.Data = new ShrinkageMasterDCLog();

            var data = await ShrinkageServices.ShrinkageGetMasterDCLog(loginService.activeUser.token, ShrinkageMasterDalkot);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }

            StateHasChanged();
        }


        private void ClearData()
        {
            DCLogName = string.Empty;

            StateHasChanged();
        }

        private async Task SaveData()
        {
            try
            {
                if (!string.IsNullOrEmpty(DCLogName))
                {
                    if (FileResult.Any(x => x.DCLogName.ToLower() == DCLogName.ToLower()) == true)
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data already exist..!");
                    }
                    else
                    {
                        isLoading = true;
                        QueryModel<ShrinkageMasterDCLog> tmp = new();
                        tmp.Data = new();
                        tmp.Data.DCLogName = DCLogName;

                        var data = await ShrinkageServices.ShrinkageInsertMasterDCLog(loginService.activeUser?.token ?? string.Empty, tmp);
                        if (data.Data != null)
                        {
                            await OnInitializedAsync();
                        }
                        isLoading = false;
                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data empty..!");
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            ClearData();
            StateHasChanged();
        }

    }
}

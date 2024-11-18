using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.CrossDock;
using SupplyChainApplication.Shared.MainModel.ReportDC;
using SupplyChainApplication.Shared.MainModel.Login;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SupplyChainApplication.Client.Pages.ReportDC
{
    public partial class InvoiceDOValue : ComponentBase
    {
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        List<ReportDOValue> LM = new List<ReportDOValue>();
        public string? alertMessage = "";
        private bool isLoading = false;
        List<CrossDockVendor> CrossDockTokoSelect = new List<CrossDockVendor>();
        List<CrossDockVendor> CrossDockVendor = new List<CrossDockVendor>();
        int IdSiteData = 0;
        string SiteNameData = "";
        private string SupplierTokoSelected = string.Empty;
        private DateTime StartDate;
        string NoLMSupplierToko = "";
        private IJSObjectReference _jsModule;
        string Address = string.Empty;
        string Phone = string.Empty;
        string TransporterName = string.Empty;
        string Invoice = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ReportDC/InvoiceDOValue.razor.js");
            await GetPriv();
            StartDate = DateTime.Now;
            await LoadMaster();
            isLoading = false;
            StateHasChanged();
        }

        private async Task LoadMaster()
        {
            CrossDockVendor.Clear();

            if (loginService.activeUser.location != string.Empty)
            {
                IdSiteData = Convert.ToInt32(loginService.activeUser.location);
                SiteNameData = loginService.locationName;
            }

            var VendorData = await CrossDockServices.GetCrossDockVendor(loginService.activeUser.token);
            if (VendorData.Data != null)
            {
                CrossDockVendor = VendorData.Data;
            }

            CrossDockTokoSelect = CrossDockVendor.Where(x => x.Type == 1).ToList();

            StateHasChanged();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/InvoiceDOValue")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/InvoiceDOValue")).moduleId);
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

        private async Task ReportInvoice(string Data)
        {
            string url = navigate.ToAbsoluteUri($"/ReportInvoiceDOValue/{Data}").ToString();
            iJSRuntime.InvokeVoidAsync("open", url, "_blank");
        }

        private async Task CheckDtaLM()
        {
            isLoading = true;
            try
            {
                var datavalTo = CrossDockVendor.Where(x => x.VendorName == SupplierTokoSelected).FirstOrDefault();

                if (!string.IsNullOrEmpty(NoLMSupplierToko) && !string.IsNullOrEmpty(NoLMSupplierToko))
                {
                    if (datavalTo != null)
                    {
                        string Data = IdSiteData.ToString() + "|" + datavalTo.IdVendor + "|" + NoLMSupplierToko + "|" + StartDate.AddDays(-1).ToString("yyyy-MM-dd") + "|" + StartDate.ToString("yyyy-MM-dd") +
                             "|" + Address + "|" + Phone + "|" + TransporterName + "|" + Invoice;
                        await ReportInvoice(Base64Encode(Data));
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Invalid Site..!");
                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Invalid LM..!");
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }


        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        private async Task ClearData()
        {
            try
            {
                SupplierTokoSelected = string.Empty;
                Address = string.Empty;
                Phone = string.Empty;
                NoLMSupplierToko = string.Empty;
                TransporterName = string.Empty;
                Invoice = string.Empty;
                StartDate = DateTime.Now;
            }
            catch (Exception ex)
            {
                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", ex.ToString());
            }
        }


    }
}

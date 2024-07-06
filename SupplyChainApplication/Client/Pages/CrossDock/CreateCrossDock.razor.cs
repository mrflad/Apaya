using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Services.ProjectPlanningServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.CrossDock;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Monitoring;
using System.ComponentModel;

namespace SupplyChainApplication.Client.Pages.CrossDock
{
    public partial class CreateCrossDock : ComponentBase
    {
        public string? alertMessage = "";
        List<CrossDockHeaderTR> TR = new List<CrossDockHeaderTR>();
        private CrossDockHeader CrossDockHeader = new CrossDockHeader();
        List<CrossDockVendor> CrossDockVendor = new List<CrossDockVendor>();
        List<CrossDockVendor> CrossDockTokoSelect= new List<CrossDockVendor>();
        List<CrossDockVendor> CrossDockVendorSelect = new List<CrossDockVendor>();
        private Guid inputFileId = Guid.NewGuid();
        private bool isModalVisible = false;
        private bool userChoice;
        private bool isConfirmButtonClicked = false;
        private bool isLoading = false;
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        int IdSiteData = 0;
        string SiteNameData = "";
        string NoLMSupplierToko = "";
        bool CheckSiteSelected = true;

        private string SupplierTokoSelected = string.Empty;
        private string ToSiteSelected= string.Empty;

        private string FromSupplierTokoId = string.Empty;
        private string FromSupplierTokoName = string.Empty;
        private string ToSiteId = string.Empty;
        private string ToSiteName = string.Empty;
        private IJSObjectReference _jsModule;
        int RButton = 1;


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/CreateCrossDock.razor.js");
            await GetPriv();
            await LoadMaster();
            isLoading = false;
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/CreateCrossDock")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/CreateCrossDock")).moduleId);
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
            CrossDockVendorSelect = CrossDockVendor.Where(x => x.Type == 2).ToList();

            StateHasChanged();
        }

        private void addLine()
        {
            CrossDockHeaderTR newData = new CrossDockHeaderTR();
          
            TR.Add(
                newData
            );
          
        }

        private async Task CheckDtaLD()
        {
            isLoading = true;
            try
            {
                var datavalFrom = CrossDockVendor.Where(x => x.VendorName == SupplierTokoSelected).FirstOrDefault();
                var datavalTo = CrossDockVendor.Where(x => x.VendorName == ToSiteSelected).FirstOrDefault();

                if (datavalFrom != null && datavalTo != null)
                {
                    QueryModel<CrossDockLMData> dataDetail = new QueryModel<CrossDockLMData>();
                    dataDetail.Data = new CrossDockLMData();
                    dataDetail.Data.SiteIdFrom = datavalFrom.IdVendor;
                    dataDetail.Data.SiteIdTo = datavalTo.IdVendor;
                    dataDetail.Data.LoadManifestNo = NoLMSupplierToko;

                    var result = await CrossDockServices.GetDataDOWithValue(loginService.activeUser.token, dataDetail);
                    if (result.isSuccess == true)
                    {
                        TR = result.Data;
                    }
                    else
                    {
                        alertMessage = result.ErrorMessage;
                    }
                }
                else
                {
                   
                }


            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();

        }

        private void deleteTask(CrossDockHeaderTR data)
        {
            TR.Remove(data);
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            userChoice = choice;

            if (choice == true && isConfirmButtonClicked == true)
            {
                await CreteCrossDock();
            }

            isModalVisible = false;

            StateHasChanged();

        }

        private async void SaveAsync()
        {

            try
            {
                var datavalFrom = CrossDockVendor.Where(x => x.VendorName == SupplierTokoSelected).FirstOrDefault();
                var datavalTo = CrossDockVendor.Where(x => x.VendorName == ToSiteSelected).FirstOrDefault();


                if (datavalFrom != null && datavalTo != null)
                {
                    FromSupplierTokoId = datavalFrom.IdVendor;
                    FromSupplierTokoName = datavalFrom.VendorName;
                    ToSiteId = datavalTo.IdVendor;
                    ToSiteName = datavalTo.VendorName;

                    isConfirmButtonClicked = true;
                    isModalVisible = true;
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Supplier atau Site tidak ditemukan..!");
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            StateHasChanged();
        }

        private async Task CreteCrossDock()
        {
            isLoading = true;
            try
            {
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();

                dataDetail.Data.CrossDockHeader.FromSiteId = IdSiteData.ToString();
                dataDetail.Data.CrossDockHeader.FromSiteName = SiteNameData;
                dataDetail.Data.CrossDockHeader.VendorCode = FromSupplierTokoId;
                dataDetail.Data.CrossDockHeader.VendorName = FromSupplierTokoName;
                dataDetail.Data.CrossDockHeader.ToSiteId = ToSiteId;
                dataDetail.Data.CrossDockHeader.ToSiteName = ToSiteName;
                dataDetail.Data.CrossDockHeader.NoLMVendor = NoLMSupplierToko;
                dataDetail.Data.CrossDockHeaderTR = TR;
                dataDetail.userEmail = loginService.activeUser.userName;

                var result = await CrossDockServices.InsertCrossDockHeader(loginService.activeUser.token, dataDetail);
                if (result.isSuccess == true)
                {
                    navigate.NavigateTo($"/OutStandingCrossDockInbond");
                }
                else
                {
                    alertMessage = result.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }

        private void ChangeData(int val)
        {
            RButton = val;
            SupplierTokoSelected = string.Empty;
            ToSiteSelected = string.Empty;
            StateHasChanged();
        }


    }
}

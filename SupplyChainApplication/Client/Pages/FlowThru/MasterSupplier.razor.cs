using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.FlowThru;
using SupplyChainApplication.Shared.MainModel.ImportTracking;

namespace SupplyChainApplication.Client.Pages.FlowThru
{
    public partial class MasterSupplier : ComponentBase
    {
        public List<ModelFlowThruMasterSupplier> FileResult = new List<ModelFlowThruMasterSupplier>();
        private List<ImportRequestVendorResultV2> ImportRequestVendorResult = new List<ImportRequestVendorResultV2>();
        private ImportRequestItemResultV2 ImportRequestItemResult = new ImportRequestItemResultV2();
        private List<fundReturnFilterValue> advanceFilter = new();
        public string? alertMessage;
        public bool showModal = false;

        private List<int> selectedItems = new List<int>();
        private bool isAdvancedFilterActive { get; set; } = false;

        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;
        private bool userChoice;
        private bool isLoading = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;

        IJSObjectReference _jsModule;

        string Remark = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        private DateTime FromDate { get; set; } = DateTime.Today;
        private DateTime EndDate { get; set; } = DateTime.Today;
        private string ErrorMessage { get; set; } = string.Empty;
        private bool IsDownloadDisabled => EndDate < FromDate || (EndDate - FromDate).TotalDays > 30;


        private class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ELogBook/SummaryLogBookPages.razor.js");
            await LoadData(fuelStockPageActive, "");
            await CheckVendor();
            await CheckItem();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/MasterSupplier")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/MasterSupplier")).moduleId);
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

        private async Task LoadData(int PageNumber, string filter)
        {
            FileResult.Clear();


            QueryModel<string> FlowThruData = new QueryModel<string>();
            FlowThruData.Data = string.Empty;

            var data = await FlowThruServices.FlowThruGetMasterSupplier(loginService.activeUser.token, FlowThruData);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }
            StateHasChanged();
        }


        private async Task CheckVendor()
        {
            try
            {
                foreach (var data in FileResult)
                {
                    QueryModel<ImportDataV2> Vendor = new QueryModel<ImportDataV2>();
                    Vendor.Data = new ImportDataV2();
                    Vendor.Data.ImportHeader.IdVendor = data.VendorNo;


                    var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, Vendor);
                    if (getVendor.Data != null)
                    {
                        ImportRequestVendorResult.Add(getVendor.Data);
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task CheckItem()
        {
            try
            {
                QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                item.Data = new ImportDataV2();

                foreach (var data in FileResult)
                {
                    if (data.ItemNo != "SAMPLE")
                    {
                        ImportDetailV2 valData = new ImportDetailV2();
                        valData.IdItem = data.ItemNo;
                        item.Data.ImportDetail.Add(valData);
                    }
                }

                var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                if (getItem.Data != null)
                {
                    ImportRequestItemResult = getItem.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }


    }
}

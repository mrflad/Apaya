using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.ReceiveWMS;
using SupplyChainApplication.Client.Services.ReceiveWMS;
using SupplyChainApplication.Client.Services.ImportTrackingV2;

namespace SupplyChainApplication.Client.Pages.ReceiveWMS
{
    public partial class ReceiveWMSSummary : ComponentBase
    {
        List<ReceiveWMSHeader> FileResult = new List<ReceiveWMSHeader>();
        List<ReceiveWMSStatus> Status = new List<ReceiveWMSStatus>();

        private List<fundReturnFilterValue> advanceFilter = new();
        //List<CrossDockHeaderTracking> CrossDockHeaderTracking = new List<CrossDockHeaderTracking>();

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

        private bool IsDownloadDisabled => EndDate < FromDate || (EndDate - FromDate).TotalDays > 30;

        private DateTime FromDate { get; set; } = DateTime.Today;
        private DateTime EndDate { get; set; } = DateTime.Today;

        string Remark = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        public class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ELogBook/SummaryLogBookPages.razor.js");
            await GetPriv();
            fuelStockPageActive = 1;
            await GetReceiveWMSHeaderPageTotal("");
            await LoadData(fuelStockPageActive, "");
            await GetReceiveWMSStatus();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/ReceiveWMSSummary")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/ReceiveWMSSummary")).moduleId);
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


        private async Task GetReceiveWMSHeaderPageTotal(string filter)
        {
            try
            {
                QueryModel<ReceiveWMSHeader> ReceiveWMSHeader = new QueryModel<ReceiveWMSHeader>();
                ReceiveWMSHeader.Data = new ReceiveWMSHeader();
                ReceiveWMSHeader.Data.Warehouse = loginService.activeUser.location;
                ReceiveWMSHeader.Data.Status = 0;
                ReceiveWMSHeader.Data.Condition = filter;

                var restRow = await ReceiveWMSServices.GetReceiveWMSHeaderPageTotal(loginService.activeUser.token, ReceiveWMSHeader);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }


        private async Task LoadData(int PageNumber, string filter)
        {
            FileResult.Clear();
            QueryModel<ReceiveWMSHeader> ReceiveWMSHeader = new QueryModel<ReceiveWMSHeader>();
            ReceiveWMSHeader.Data = new ReceiveWMSHeader();
            ReceiveWMSHeader.Data.Warehouse = loginService.activeUser.location;
            ReceiveWMSHeader.Data.Status = 0;
            ReceiveWMSHeader.Data.PageNumber = PageNumber;
            ReceiveWMSHeader.Data.Condition = filter;

            var data = await ReceiveWMSServices.GetReceiveWMSHeaderPage(loginService.activeUser.token, ReceiveWMSHeader);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }

            StateHasChanged();
        }

        private async Task GetReceiveWMSStatus()
        {
            try
            {
                QueryModel<string> TmpVal = new QueryModel<string>();
                TmpVal.Data = string.Empty;

                var restRow = await ReceiveWMSServices.GetReceiveWMSStatus(loginService.activeUser.token, TmpVal);
                Status = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task GetDetail(string id)
        {
            string priv = "VW";
            navigate.NavigateTo($"/ReceiveWMSDetail/{id}");
        }

        private async Task GetPage(int page)
        {
            fundReturnPageActive = page;
            isLoading = true;
            string getFundReturnDocumentParam = string.Empty;

            if (isAdvancedFilterActive)
            {
                string compileCond = "WHERE ";

                foreach (var fil in advanceFilter)
                {
                    if (fil.type.Equals("TrailerId"))
                    {
                        compileCond += $"TrailerId LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("SourceId"))
                    {
                        compileCond += $"SourceId LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("SourceName"))
                    {
                        compileCond += $"SourceName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                }

                compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                //compileCond = $"{activeUser.location}!_!" + compileCond;
                fuelStockPageActive = page;
                await LoadData(fuelStockPageActive, compileCond);

            }
            else
            {
                fuelStockPageActive = page;
                await LoadData(fuelStockPageActive, "");
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task fundReturnAdvanceFilter()
        {
            try
            {
                if (!advanceFilter.Any(x => x.type.Length < 1))
                {
                    if (advanceFilter.Any(x => !validateInputFilter(x.value)))
                    {
                        await _jsModule.InvokeVoidAsync("showAlert", "Input Value is not Valid !");
                        return;
                    }

                    QueryModel<string> param = new();
                    //fundReturnFilterActive = true;
                    isAdvancedFilterActive = true;
                    isLoading = true;
                    //FundReturnService.fundReturns = new();
                    //FundReturnService.fundReturns.Clear();
                    fundReturnPageActive = 1;

                    string compileCond = "WHERE ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("TrailerId"))
                        {
                            compileCond += $"TrailerId LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("SourceId"))
                        {
                            compileCond += $"SourceId LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("SourceName"))
                        {
                            compileCond += $"SourceName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await GetReceiveWMSHeaderPageTotal(compileCond);

                    isLoading = false;
                    StateHasChanged();
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Please Select Filter Type !");
                }
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
        }

        private async Task resetFundReturnFilter()
        {
            try
            {
                isLoading = true;
                //fundReturnFilterActive = false;
                isAdvancedFilterActive = false;
                fundReturnPageActive = 1;
                QueryModel<string> param = new();

                await GetReceiveWMSHeaderPageTotal("");
                await LoadData(1, "");

                isLoading = false;
                advanceFilter.Clear();
                //advanceFilter.Add(new());
                StateHasChanged();
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
        }

        private bool validateInputFilter(string paramValue)
        {
            //if (paramValue.Any(x => !char.IsLetterOrDigit(x)))
            //    return false;

            if (paramValue.Length < 1)
                return false;

            return true;
        }

        private async Task DownloadReceiveChecker()
        {
            isLoading = true;

            try
            {
                QueryModel<ReceiveWMSCheckerDownload> ReceiveWMSCheckerDownload = new();
                ReceiveWMSCheckerDownload.Data = new();
                ReceiveWMSCheckerDownload.Data.Warehouse = loginService.activeUser.location;
                ReceiveWMSCheckerDownload.Data.DateFrom = FromDate;
                ReceiveWMSCheckerDownload.Data.DateTo = EndDate;

                var data = await ReceiveWMSServices.GetReceiveWMSCheckerDownload(loginService.activeUser.token, ReceiveWMSCheckerDownload);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "ExportChecker_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task DownloadReceiveDetail()
        {
            isLoading = true;

            try
            {
                QueryModel<ReceiveWMSDetailDownload> ReceiveWMSDetailDownload = new();
                ReceiveWMSDetailDownload.Data = new();
                ReceiveWMSDetailDownload.Data.Warehouse = loginService.activeUser.location;
                ReceiveWMSDetailDownload.Data.DateFrom = FromDate;
                ReceiveWMSDetailDownload.Data.DateTo = EndDate;

                var data = await ReceiveWMSServices.GetReceiveWMSDetailDownload(loginService.activeUser.token, ReceiveWMSDetailDownload);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "ExportDetail_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            isLoading = false;
            StateHasChanged();
        }


    }
}

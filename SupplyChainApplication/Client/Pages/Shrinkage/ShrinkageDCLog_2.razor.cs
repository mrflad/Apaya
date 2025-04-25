using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Shrinkage;
using SupplyChainApplication.Client.Services.Shrinkage;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using DocumentFormat.OpenXml.Bibliography;
using AntDesign;
using Microsoft.AspNetCore.Components.Forms;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using static SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise.UploadPI;
using DocumentFormat.OpenXml.Vml;

namespace SupplyChainApplication.Client.Pages.Shrinkage
{
    public partial class ShrinkageDCLog_2 : ComponentBase
    {
        public List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> FileResult = new();
        public List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> ResultMonthYear = new();
        public List<ShrinkageDCLog> UploadFile = new();



        // public List<ImportTracking> StatusResult = new List<ImportTracking>();
        private List<fundReturnFilterValue> advanceFilter = new();

        List<ShrinkageMasterSite> MasterSite = new List<ShrinkageMasterSite>();
        List<ShrinkageMasterMonth> MasterMonth = new List<ShrinkageMasterMonth>();
        List<ShrinkageMasterYear> MasterYear = new List<ShrinkageMasterYear>();
        List<ShrinkageMasterDCLog> MasterDCLogName = new List<ShrinkageMasterDCLog>();

        private Guid inputFileId = Guid.NewGuid();

        public string? alertMessage;
        public bool showModal = false;
        private string activeTab = "list";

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

        string tmpDc = string.Empty;
        string tmpDcName = string.Empty;
        string SelectSite = string.Empty;

        string tmpSiteDelete = string.Empty;
        string tmpSiteDeleteDC = string.Empty;
        int SiteDeleteDCMonth = 0;
        int tmpSiteDeleteDCYear = 0;

        private string ToastMessage = string.Empty;
        private bool ShowToast = false;

        bool isAddSiteDetail = false;
        private bool ShowModal = false;
        private bool ShowModalAll = false;

        string SelectDCSiteManual = string.Empty;
        string SelectSiteManual = string.Empty;
        string SelectMonthManual = string.Empty;
        string SelectYearManual = string.Empty;
        string SelectDCLogManual = string.Empty;

        int Type = 1;
        List<int> MasterType = new List<int> { 1, 2 };

        string searchText = "";
        List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> FilteredSites => string.IsNullOrWhiteSpace(searchText) ? ResultMonthYear : ResultMonthYear.Where(s => s.SiteCode.Contains(searchText, StringComparison.OrdinalIgnoreCase) || s.SiteName.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();


        IJSObjectReference _jsModule;

        string Remark = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        private class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ImportTrackingV2/DetailProformaInvoice.razor.js");
            await GetPriv();
            fuelStockPageActive = 1;
            await ShrinkageGetDCLog_UITotalRow("");
            await LoadData(fuelStockPageActive, "");
            await GetSite();
            await GetMonth();
            await GetYear();
            await GetDCLog();
            isLoading = false;
        }

        private async Task GetSite()
        {
            MasterSite.Clear();

            QueryModel<ShrinkageMasterSite> ShrinkageMasterSite = new QueryModel<ShrinkageMasterSite>();
            ShrinkageMasterSite.Data = new ShrinkageMasterSite();

            var data = await ShrinkageServices.ShrinkageGetMasterSite(loginService.activeUser.token, ShrinkageMasterSite);
            if (data.Data != null)
            {
                MasterSite = data.Data;
            }

            StateHasChanged();
        }

        private async Task ShrinkageGetDCLog_UITotalRow(string filter)
        {
            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> ShrinkageGetDCLog_UITotalRow = new();
                ShrinkageGetDCLog_UITotalRow.Data = new();
                ShrinkageGetDCLog_UITotalRow.Data.Condition = filter;

                var restRow = await ShrinkageServices.ShrinkageGetDCLog_UITotalRow(loginService.activeUser.token, ShrinkageGetDCLog_UITotalRow);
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


            QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> ShrinkageGetDCLog_UI = new();
            ShrinkageGetDCLog_UI.Data = new();
            ShrinkageGetDCLog_UI.Data.PageNumber = PageNumber;
            ShrinkageGetDCLog_UI.Data.Condition = filter;

            var data = await ShrinkageServices.ShrinkageGetDCLog_UI(loginService.activeUser.token, ShrinkageGetDCLog_UI);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }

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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/ShrinkageDCLog")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/ShrinkageDCLog")).moduleId);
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
                    if (fil.type.Equals("DCCode"))
                    {
                        compileCond += $"DCCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("DCName"))
                    {
                        compileCond += $"DCName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Month"))
                    {
                        compileCond += $"Month LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Year"))
                    {
                        compileCond += $"Year LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
                        if (fil.type.Equals("DCCode"))
                        {
                            compileCond += $"DCCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("DCName"))
                        {
                            compileCond += $"DCName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Month"))
                        {
                            compileCond += $"Month LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Year"))
                        {
                            compileCond += $"Year LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await ShrinkageGetDCLog_UITotalRow(compileCond);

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

                await ShrinkageGetDCLog_UITotalRow("");
                await LoadData(1, "");

                isLoading = false;
                advanceFilter.Clear();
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

        private async Task<List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog>> CheckSite(int Month, int Year, string DC, string DCName)
        {
            isLoading = true;
            ResultMonthYear.Clear();
            tmpDc = DC;
            tmpDcName = DCName;
            List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> Result = new();

            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> DCLog = new();
                DCLog.Data = new();
                DCLog.Data.Month = Month;
                DCLog.Data.Year = Year;

                var data = await ShrinkageServices.ShrinkageGetDCLog_BySiteCodeMY(loginService.activeUser.token, DCLog);
                if (data.Data != null)
                {
                    ResultMonthYear = data.Data;
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
            return Result;
        }

        private async Task CloseModal()
        {
            ResultMonthYear.Clear();
            tmpDc = string.Empty;
            tmpDcName = string.Empty;
            SelectSite = string.Empty;
            tmpSiteDelete = string.Empty;
        }

        private async Task SaveNewSite()
        {
            
            try
            {
                if (!string.IsNullOrEmpty(SelectSite))
                {
                    if (ResultMonthYear.Any(x => x.DCCode.ToLower() == tmpDc.ToLower() && x.SiteCode.ToLower() == SelectSite.ToLower()))
                    {

                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", ResultMonthYear.Where(x => x.DCCode == tmpDc && x.SiteCode == SelectSite).FirstOrDefault()?.SiteName + " already exist..!");

                        //ShowToast = true;
                        //ToastMessage = ResultMonthYear.Where(x => x.DCCode == tmpDc && x.SiteCode == SelectSite).FirstOrDefault()?.SiteName + " already exist..!";

                        //await Task.Delay(3000).ContinueWith(_ =>
                        //{
                        //    ShowToast = false;
                        //    ToastMessage = string.Empty;
                        //    InvokeAsync(StateHasChanged);
                        //});
                    }
                    else
                    {
                        isLoading = true;
                        QueryModel<List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog>> DCLog = new();
                        DCLog.Data = new();

                        SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog tmp = new ();

                        tmp.DCLogName = ResultMonthYear.Where(x => x.DCCode == tmpDc).FirstOrDefault()?.DCLogName ?? string.Empty;
                        tmp.Month = ResultMonthYear.Where(x => x.DCCode == tmpDc).FirstOrDefault()?.Month ?? 0;
                        tmp.Year = ResultMonthYear.Where(x => x.DCCode == tmpDc).FirstOrDefault()?.Year ?? 0;
                        tmp.DCCode = tmpDc;
                        tmp.DCName = tmpDcName;
                        tmp.SiteCode = SelectSite;
                        tmp.SiteName = MasterSite.Where(x => x.SiteCode == SelectSite).FirstOrDefault()?.SiteName ?? string.Empty;

                        DCLog.Data.Add(tmp);

                        var data = await ShrinkageServices.ShrinkageInsertDCLog(loginService.activeUser?.token ?? string.Empty, DCLog);
                        if (data.Data != null)
                        {
                            await CheckSite(tmp.Month, tmp.Year, tmpDc, tmpDcName);
                        }
                        activeTab = "list";
                        isLoading = false;
                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Please Select Site..!");

                    //ShowToast = true;
                    //ToastMessage = "Please Select Site..!";

                    //await Task.Delay(3000).ContinueWith(_ =>
                    //{
                    //    ShowToast = false;
                    //    ToastMessage = string.Empty;
                    //    InvokeAsync(StateHasChanged);
                    //});
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            SelectSite = string.Empty;
            StateHasChanged();
        }

        private async Task ShowConfirmation(string Site)
        {
            ShowModal = true;
            tmpSiteDelete = Site;

        }

        private void CloseConfirm()
        {
            ShowModal = false;
            tmpSiteDelete = string.Empty;
        }

        private async Task DeleteItemSite()
        {
            isLoading = true;
            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> tmp = new();
                tmp.Data = new();
                tmp.Data.Month = ResultMonthYear.Where(x => x.DCCode == tmpDc).FirstOrDefault()?.Month ?? 0;
                tmp.Data.Year = ResultMonthYear.Where(x => x.DCCode == tmpDc).FirstOrDefault()?.Year ?? 0;
                tmp.Data.DCCode = tmpDc;
                tmp.Data.SiteCode = tmpSiteDelete;

                var data = await ShrinkageServices.ShrinkageDeleteDCLog_Site(loginService.activeUser?.token ?? string.Empty, tmp);
                if (data.Data != null)
                {
                    await CheckSite(tmp.Data.Month, tmp.Data.Year, tmpDc, tmpDcName);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }


            ShowModal = false;
            tmpSiteDelete = string.Empty;
            isLoading = false;
            StateHasChanged();
        }

        private async Task ShowConfirmationAll(string DC, int month, int year)
        {
            ShowModalAll = true;
            tmpSiteDeleteDC = DC;
            SiteDeleteDCMonth = month;
            tmpSiteDeleteDCYear = year;

        }

        private void CloseConfirmAll()
        {
            ShowModalAll = false;
            tmpSiteDeleteDC = string.Empty;
            SiteDeleteDCMonth = 0;
            tmpSiteDeleteDCYear = 0;
        }

        private async Task DeleteItemSiteAll()
        {
            isLoading = true;
            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> tmp = new();
                tmp.Data = new();
                tmp.Data.Month = SiteDeleteDCMonth;
                tmp.Data.Year = tmpSiteDeleteDCYear;
                tmp.Data.DCCode = tmpSiteDeleteDC;

                var data = await ShrinkageServices.ShrinkageDeleteDCLog_ALL(loginService.activeUser?.token ?? string.Empty, tmp);
                if (data.Data != null)
                {
                    await OnInitializedAsync();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }


            ShowModalAll = false;
            tmpSiteDeleteDC = string.Empty;
            SiteDeleteDCMonth = 0;
            tmpSiteDeleteDCYear = 0;
            isLoading = false;
            StateHasChanged();
        }

        private async Task GetMonth()
        {
            MasterMonth.Clear();

            QueryModel<ShrinkageMasterMonth> Month = new QueryModel<ShrinkageMasterMonth>();
            Month.Data = new ShrinkageMasterMonth();

            var data = await ShrinkageServices.ShrinkageGetMasterMonth(loginService.activeUser.token, Month);
            if (data.Data != null)
            {
                MasterMonth = data.Data;
            }

            StateHasChanged();
        }

        private async Task GetYear()
        {
            MasterYear.Clear();

            QueryModel<ShrinkageMasterYear> Year = new QueryModel<ShrinkageMasterYear>();
            Year.Data = new ShrinkageMasterYear();

            var data = await ShrinkageServices.ShrinkageGetMasterYear(loginService.activeUser.token, Year);
            if (data.Data != null)
            {
                MasterYear = data.Data;
            }

            StateHasChanged();
        }

        private async Task GetDCLog()
        {
            MasterDCLogName.Clear();

            QueryModel<ShrinkageMasterDCLog> DCLog = new QueryModel<ShrinkageMasterDCLog>();
            DCLog.Data = new ShrinkageMasterDCLog();

            var data = await ShrinkageServices.ShrinkageGetMasterDCLog(loginService.activeUser.token, DCLog);
            if (data.Data != null)
            {
                MasterDCLogName = data.Data;
            }

            StateHasChanged();
        }

        private void ClearData()
        {
            SelectDCSiteManual = string.Empty;
            SelectSiteManual = string.Empty;
            SelectMonthManual = string.Empty;
            SelectYearManual = string.Empty;
            SelectDCLogManual = string.Empty;

            UploadFile.Clear();
            inputFileId = Guid.NewGuid();
            Type = 1;
            StateHasChanged();
        }

        private async void AddNewDCLog()
        {
            isLoading = true;
            try
            {
                if (Type == 1)
                {

                    QueryModel<List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog>> DCLog = new();
                    DCLog.Data = new();

                    SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog tmp = new();

                    tmp.DCLogName = SelectDCLogManual;
                    tmp.Month = Convert.ToInt32(SelectMonthManual);
                    tmp.Year = Convert.ToInt32(SelectYearManual);
                    tmp.DCCode = SelectDCSiteManual;
                    tmp.DCName = MasterSite.Where(x => x.SiteCode == SelectDCSiteManual).FirstOrDefault()?.SiteName ?? string.Empty; ;
                    tmp.SiteCode = SelectSiteManual;
                    tmp.SiteName = MasterSite.Where(x => x.SiteCode == SelectSiteManual).FirstOrDefault()?.SiteName ?? string.Empty;

                    DCLog.Data.Add(tmp);

                    var val = await CheckSiteAll(tmp.Month, tmp.Year);
                    if (val != null)
                    {
                        if (val.Any(x => x.SiteCode.ToLower() == tmp.SiteCode.ToLower() && x.DCCode.ToLower() == tmp.DCCode.ToLower() && x.DCLogName.ToLower() == tmp.DCLogName.ToLower()
                            && x.Month == tmp.Month && x.Year == tmp.Year) == false)
                        {
                            var result = await ShrinkageServices.ShrinkageInsertDCLog(loginService.activeUser?.token ?? string.Empty, DCLog);
                            if (result.isSuccess == true)
                            {
                                await OnInitializedAsync();
                                ClearData();

                            }
                            else
                            {
                                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                                StateHasChanged();
                                ClearData();

                            }
                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Already Exist..!");
                            ClearData();
                        }
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Null..!");
                        ClearData();
                    }
                }
                else
                {
                    QueryModel<List<ShrinkageDCLog>> Target = new QueryModel<List<ShrinkageDCLog>>();
                    Target.Data = new ();

                    if (UploadFile.Count() != 0)
                    {
                        var groupedData = UploadFile.GroupBy(f => new { f.Year});

                        if (groupedData.Count() == 1)
                        {
                           
                                foreach (var tmpData in UploadFile)
                                {
                                    var check = await CheckSiteAll(tmpData.Month, groupedData.FirstOrDefault().Key.Year);
                                    if (check != null)
                                    {
                                        if (check.Any(x => x.SiteCode.ToLower() == tmpData.SiteCode.ToLower() && x.DCCode.ToLower() == tmpData.DCCode.ToLower()
                                            && x.DCLogName.ToLower() == tmpData.DCLogName.ToLower() && x.Month == tmpData.Month && x.Year == tmpData.Year) == false)
                                        {
                                            ShrinkageDCLog data = new();


                                            data.DCLogName = tmpData.DCLogName;
                                            data.DCCode = tmpData.DCCode;
                                            data.DCName = tmpData.DCName;
                                            data.SiteCode = tmpData.SiteCode;
                                            data.SiteName = tmpData.SiteName;
                                            data.Month = tmpData.Month;
                                            data.Year = tmpData.Year;

                                            Target.Data.Add(data);
                                        }
                                        else
                                        {
                                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Already Exist..! " + tmpData.SiteName);
                                            Target.Data.Clear();
                                            ClearData();
                                            break;
                                        }
                                    }
                                }

                                if (Target.Data.Count() != 0)
                                {
                                    var result = await ShrinkageServices.ShrinkageInsertDCLog(loginService.activeUser.token, Target);
                                    if (result.isSuccess == true)
                                    {
                                        await OnInitializedAsync();
                                        ClearData();
                                        StateHasChanged();
                                    }
                                    else
                                    {
                                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                                        ClearData();
                                        StateHasChanged();
                                    }
                                }
                                else
                                {
                                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Target Nul..!");
                                    Target.Data.Clear();
                                    ClearData();
                                }

                          
                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Year must be equal..");
                            ClearData();
                        }
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data File Null..");
                        ClearData();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task<List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog>> CheckSiteAll(int Month, int Year)
        {
            isLoading = true;
            List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> Result = new();

            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> DCLog = new();
                DCLog.Data = new();
                DCLog.Data.Month = Month;
                DCLog.Data.Year = Year;

                var data = await ShrinkageServices.ShrinkageGetDCLog_BySiteCodeMY(loginService.activeUser.token, DCLog);
                if (data.Data != null)
                {
                    Result = data.Data;
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
            return Result;
        }

        public async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            UploadFile.Clear();
            //ResultHeader = new ImportPIHeaderV2();
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    UploadFile.Clear();
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Maximum File Size 5Mb !");
                }
                else
                {
                    Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        UploadFile.Clear();
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Only Excel File !");
                    }
                    else
                    {
                        await SplitExcel(e.File);

                    }

                }

            }
            catch (Exception ex)
            {
                //Clear();
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async void DownloadTemplate()
        {
            isLoading = true;

            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> Target = new();
                Target.Data = new();

                var tmpVal = await ShrinkageServices.ShrinkageGetTemplateDCLog(loginService.activeUser.token, Target);
                if (tmpVal.Data != null)
                {
                    var contentType = new MemoryStream(tmpVal.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", "TemplateDCLog_" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + ".xlsx", streamRef);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;

            StateHasChanged();
        }

        private async void DownloadDCLog()
        {
            isLoading = true;

            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageDCLog> Target = new();
                Target.Data = new();

                var tmpVal = await ShrinkageServices.ShrinkageGetDCLogDownload(loginService.activeUser.token, Target);
                if (tmpVal.Data != null)
                {
                    var contentType = new MemoryStream(tmpVal.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", "DCLog_" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + ".xlsx", streamRef);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;

            StateHasChanged();
        }

        private async Task SplitExcel(IBrowserFile file)
        {

            int tmpVal = 1;
            try
            {
                var buffer = new byte[file.Size];
                await file.OpenReadStream().ReadAsync(buffer);

                using (var ms = new MemoryStream(buffer))
                {
                    var loadOptions = new ClosedXML.Excel.LoadOptions
                    {
                        GraphicEngine = NoGraphicsEngine.Instance
                    };

                    using (var workbook = new XLWorkbook(ms, loadOptions))
                    {
                        var worksheet = workbook.Worksheet(1);
                        while (true)
                        {
                            tmpVal++;

                            ShrinkageDCLog tmp = new();

                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                tmp.DCLogName = worksheet.Cell("A" + tmpVal).Value.ToString();
                                tmp.DCCode = worksheet.Cell("B" + tmpVal).Value.ToString().Substring(0, 5);
                                tmp.DCName = MasterSite.Where(x => x.SiteCode == worksheet.Cell("B" + tmpVal).Value.ToString().Substring(0, 5)).FirstOrDefault()?.SiteName ?? string.Empty;
                                tmp.SiteCode = worksheet.Cell("C" + tmpVal).Value.ToString().Substring(0, 5);
                                tmp.SiteName = MasterSite.Where(x => x.SiteCode == worksheet.Cell("C" + tmpVal).Value.ToString().Substring(0, 5)).FirstOrDefault()?.SiteName ?? string.Empty;
                                tmp.Month = Convert.ToInt32(worksheet.Cell("D" + tmpVal).Value.ToString());
                                tmp.Year = Convert.ToInt32(worksheet.Cell("E" + tmpVal).Value.ToString());                            
                                
                                UploadFile.Add(tmp);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
                throw;
            }
        }

    }
}

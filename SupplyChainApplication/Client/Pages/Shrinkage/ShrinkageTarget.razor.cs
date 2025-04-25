using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Shrinkage;
using System.Text.RegularExpressions;
using System.Net.Http.Headers;
using static System.Net.Mime.MediaTypeNames;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel;
using ClosedXML.Excel;
using static SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise.UploadPI;
using System.Globalization;

namespace SupplyChainApplication.Client.Pages.Shrinkage
{
    public partial class ShrinkageTarget : ComponentBase
    {
        public List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget> FileResult = new ();
        public List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget> UploadFile = new();

        // public List<ImportTracking> StatusResult = new List<ImportTracking>();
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
        string SelectSite = string.Empty;
        string SelectMonth = string.Empty;
        string SelectYear = string.Empty;
        string SelectDalkot = string.Empty;
        string SelectRM = string.Empty;
        string SelectKorwil = string.Empty;
        string SelectDCLog = string.Empty;

        bool isDelete = false;
        private Guid inputFileId = Guid.NewGuid();


        IJSObjectReference _jsModule;

        string Remark = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        int Type = 1;

        List<ShrinkageMasterSite> MasterSite = new List<ShrinkageMasterSite>();
        List<ShrinkageMasterMonth> MasterMonth = new List<ShrinkageMasterMonth>();
        List<ShrinkageMasterYear> MasterYear = new List<ShrinkageMasterYear>();
        List<ShrinkageMasterDalkot> MasterDalkot = new List<ShrinkageMasterDalkot>();
        List<ShrinkageMasterRM> MasterRM = new List<ShrinkageMasterRM>();
        List<ShrinkageMasterKorwil> MasterKorwil = new List<ShrinkageMasterKorwil>();
        List<ShrinkageMasterDCLog> MasterDCLogName = new List<ShrinkageMasterDCLog>();
        decimal TargetKnown = 0;
        decimal TargetUnKnown = 0;

        List<int> MasterType = new List<int> { 1, 2 };

        private string FormatNumber(decimal value)
        {
            return value.ToString("#,0", CultureInfo.InvariantCulture); // Format number with thousands separator
        }

        private decimal ParseNumber(string value)
        {
            // Remove thousands separator (if any) before parsing
            value = value.Replace(",", "");
            decimal.TryParse(value, out var result);
            return result;
        }

        private string TargetKnownInput
        {
            get => FormatNumber(TargetKnown);
            set => TargetKnown = ParseNumber(value);
        }

        private string TargetUnKnownInput
        {
            get => FormatNumber(TargetUnKnown);
            set => TargetUnKnown = ParseNumber(value);
        }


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
            await ShrinkageGetTarget_UITotalRow("");
            await LoadData(fuelStockPageActive, "");
            await GetSite();
            await GetMonth();
            await GetYear();
            await GetDalkot();
            await GetRM();
            await GetKorwil();
            await GetDCLog();
            isLoading = false;
        }

        private async Task ShrinkageGetTarget_UITotalRow(string filter)
        {
            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget> ShrinkageTarget = new();
                ShrinkageTarget.Data = new ();
                ShrinkageTarget.Data.Condition = filter;

                var restRow = await ShrinkageServices.ShrinkageGetTarget_UITotalRow(loginService.activeUser.token, ShrinkageTarget);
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

            QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget> ShrinkageGetTarget_UI = new ();
            ShrinkageGetTarget_UI.Data = new ();
            ShrinkageGetTarget_UI.Data.PageNumber = PageNumber;
            ShrinkageGetTarget_UI.Data.Condition = filter;

            var data = await ShrinkageServices.ShrinkageGetTarget_UI(loginService.activeUser.token, ShrinkageGetTarget_UI);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }

            StateHasChanged();
        }

        private async Task<List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget>> CheckTargetExist(int Month, int Year)
        {
            List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget> Result = new();

            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget> ShrinkageGetTarget_UI = new();
                ShrinkageGetTarget_UI.Data = new();
                ShrinkageGetTarget_UI.Data.Month = Month;
                ShrinkageGetTarget_UI.Data.Year = Year;

                var data = await ShrinkageServices.ShrinkageGetTarget_BySiteCodeMY(loginService.activeUser.token, ShrinkageGetTarget_UI);
                if (data.Data != null)
                {
                    Result = data.Data;
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return Result;    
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/ShrinkageTarget")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/ShrinkageTarget")).moduleId);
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
                    if (fil.type.Equals("SiteCode"))
                    {
                        compileCond += $"SiteCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("SiteName"))
                    {
                        compileCond += $"SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Month"))
                    {
                        compileCond += $"Month LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Year"))
                    {
                        compileCond += $"Year LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("RMName"))
                    {
                        compileCond += $"RMName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("KorwilName"))
                    {
                        compileCond += $"KorwilName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
                        if (fil.type.Equals("SiteCode"))
                        {
                            compileCond += $"SiteCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("SiteName"))
                        {
                            compileCond += $"SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Month"))
                        {
                            compileCond += $"Month LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Year"))
                        {
                            compileCond += $"Year LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("RMName"))
                        {
                            compileCond += $"RMName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("KorwilName"))
                        {
                            compileCond += $"KorwilName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await ShrinkageGetTarget_UITotalRow(compileCond);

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

                await ShrinkageGetTarget_UITotalRow("");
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

        private void ClearData()
        {
            SelectSite = string.Empty;
            SelectMonth = string.Empty;
            SelectYear = string.Empty;
            SelectDalkot = string.Empty;
            SelectRM = string.Empty;
            SelectKorwil = string.Empty;
            SelectDCLog = string.Empty;
            TargetKnown = 0;
            TargetUnKnown = 0;

            UploadFile.Clear();
            inputFileId = Guid.NewGuid();
            Type = 1;
            StateHasChanged();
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

        private async Task GetDalkot()
        {
            MasterDalkot.Clear();

            QueryModel<ShrinkageMasterDalkot> Dalkot = new QueryModel<ShrinkageMasterDalkot>();
            Dalkot.Data = new ShrinkageMasterDalkot();

            var data = await ShrinkageServices.ShrinkageGetMasterDalkot(loginService.activeUser.token, Dalkot);
            if (data.Data != null)
            {
                MasterDalkot = data.Data;
            }

            StateHasChanged();
        }

        private async Task GetRM()
        {
            MasterRM.Clear();

            QueryModel<ShrinkageMasterRM> RM = new QueryModel<ShrinkageMasterRM>();
            RM.Data = new ShrinkageMasterRM();

            var data = await ShrinkageServices.ShrinkageGetMasterRM(loginService.activeUser.token, RM);
            if (data.Data != null)
            {
                MasterRM = data.Data;
            }

            StateHasChanged();
        }

        private async Task GetKorwil()
        {
            MasterKorwil.Clear();

            QueryModel<ShrinkageMasterKorwil> Korwil = new QueryModel<ShrinkageMasterKorwil>();
            Korwil.Data = new ShrinkageMasterKorwil();

            var data = await ShrinkageServices.ShrinkageGetMasterKorwil(loginService.activeUser.token, Korwil);
            if (data.Data != null)
            {
                MasterKorwil = data.Data;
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

        private async void AddNewTarget()
        {
            isLoading = true;
            try
            {
                if (Type == 1)
                {
                    QueryModel<List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget>> Target = new QueryModel<List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget>>();
                    Target.Data = new List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget>();

                    SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget data = new SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget();

                    data.SiteCode = SelectSite;
                    data.SiteName = MasterSite.Where(x => x.SiteCode == SelectSite).FirstOrDefault()?.SiteName ?? string.Empty;
                    data.Month = Convert.ToInt32(SelectMonth);
                    data.Year = Convert.ToInt32(SelectYear);
                    data.TargetKnownLossValue = TargetKnown;
                    data.TargetUnknownLossValue = TargetUnKnown;
                    data.DalkotCode = SelectDalkot;
                    data.DalkotName = MasterDalkot.Where(x => x.DalkotCode == SelectDalkot).FirstOrDefault()?.DalkotName ?? string.Empty;
                    data.RMName = SelectRM;
                    data.KorwilName = SelectKorwil;
                    data.DCLogName = SelectDCLog;
                    Target.Data.Add(data);

                    var val = await CheckTargetExist(data.Month, data.Year);
                    if (val != null)
                    {
                        if (val.Any(x => x.SiteCode.ToLower() == data.SiteCode.ToLower() && x.Month == data.Month && x.Year == data.Year) == false)
                        {
                            var result = await ShrinkageServices.ShrinkageInsertTarget(loginService.activeUser.token, Target);
                            if (result.isSuccess == true)
                            {
                                await OnInitializedAsync();
                                StateHasChanged();
                            }
                            else
                            {
                                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                                StateHasChanged();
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
                    QueryModel<List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget>> Target = new QueryModel<List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget>>();
                    Target.Data = new List<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget>();

                    if (UploadFile.Count() != 0)
                    {
                        var groupedData = UploadFile.GroupBy(f => new { f.Year});

                        if (groupedData.Count() == 1)
                        {

                            foreach (var tmpData in UploadFile)
                            {
                                var check = await CheckTargetExist(tmpData.Month, groupedData.FirstOrDefault().Key.Year);
                                if (check != null)
                                {

                                    if (check.Any(x => x.SiteCode.ToLower() == tmpData.SiteCode.ToLower() && x.Month == tmpData.Month && x.Year == tmpData.Year) == false)
                                    {
                                        SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget data = new SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget();

                                        data.SiteCode = tmpData.SiteCode;
                                        data.SiteName = tmpData.SiteName;
                                        data.Month = tmpData.Month;
                                        data.Year = tmpData.Year;
                                        data.TargetKnownLossValue = tmpData.TargetKnownLossValue;
                                        data.TargetUnknownLossValue = tmpData.TargetUnknownLossValue;
                                        data.DalkotCode = tmpData.DalkotCode;
                                        data.DalkotName = tmpData.DalkotName;
                                        data.RMName = tmpData.RMName;
                                        data.KorwilName = tmpData.KorwilName;
                                        data.DCLogName = tmpData.DCLogName;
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
                                var result = await ShrinkageServices.ShrinkageInsertTarget(loginService.activeUser.token, Target);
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

        private async Task DeleteTarget()
        {
            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget> ShrinkageGetTarget_UI = new();
                ShrinkageGetTarget_UI.Data = new();
                ShrinkageGetTarget_UI.Data.SiteCode = SelectSite;
                ShrinkageGetTarget_UI.Data.Month = Convert.ToInt32(SelectMonth);
                ShrinkageGetTarget_UI.Data.Year = Convert.ToInt32(SelectYear);

                var data = await ShrinkageServices.ShrinkageDeleteTarget(loginService.activeUser.token, ShrinkageGetTarget_UI);
                if (data.Data != null)
                {
                    if (data.isSuccess)
                    {
                        await OnInitializedAsync();
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Delete Failed..!");
                    }
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isDelete = false;
            StateHasChanged();
        }

        private async Task UpdateTarget()
        {
            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget> ShrinkageGetTarget_UI = new();
                ShrinkageGetTarget_UI.Data = new();
                ShrinkageGetTarget_UI.Data.SiteCode = SelectSite;
                ShrinkageGetTarget_UI.Data.Month = Convert.ToInt32(SelectMonth);
                ShrinkageGetTarget_UI.Data.Year =Convert.ToInt32(SelectYear);
                ShrinkageGetTarget_UI.Data.TargetKnownLossValue = TargetKnown;
                ShrinkageGetTarget_UI.Data.TargetUnknownLossValue = TargetUnKnown;
                ShrinkageGetTarget_UI.Data.DalkotCode = SelectDalkot;
                ShrinkageGetTarget_UI.Data.DalkotName = MasterDalkot.Where(x => x.DalkotCode == SelectDalkot).FirstOrDefault()?.DalkotName ?? string.Empty; ;
                ShrinkageGetTarget_UI.Data.RMName = SelectRM;
                ShrinkageGetTarget_UI.Data.KorwilName = SelectKorwil;
                ShrinkageGetTarget_UI.Data.DCLogName = SelectDCLog;

                var data = await ShrinkageServices.ShrinkageUpdateTarget(loginService.activeUser.token, ShrinkageGetTarget_UI);
                if (data.Data != null)
                {
                    if (data.isSuccess)
                    {
                        await OnInitializedAsync();
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Delete Failed..!");
                    }
                }
                StateHasChanged();
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async void PrepateUpdateTarget(string SiteCode, string Month, string Year, string Dalkot, string RM, string Korwil, string DCLog, decimal Known, decimal Unknown)
        {
            ClearData();
            SelectSite = SiteCode;
            SelectMonth = Month;
            SelectYear = Year;
            SelectDalkot = Dalkot;
            SelectRM = RM;
            SelectKorwil = Korwil;
            SelectDCLog = DCLog;
            TargetKnown = Known;
            TargetUnKnown = Unknown;
        }

        private async void PrepateCancelTarget(string SiteCode, string Month, string Year)
        {
            ClearData();
            SelectSite = SiteCode;
            SelectMonth = Month;
            SelectYear = Year;
            isDelete = true;
            StateHasChanged();
        }

        private async void CancelTarget()
        {
            ClearData();
            isDelete = false;
            StateHasChanged();
        }

        public async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            //ResultDetail.Clear();
            //ResultHeader = new ImportPIHeaderV2();
            UploadFile.Clear();
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    //Clear();
                    //await NoticeWithIcon(NotificationType.Error, "Maximum File Size 5Mb !");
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
                UploadFile.Clear();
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
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget> Target = new ();
                Target.Data = new ();              

                var tmpVal = await ShrinkageServices.ShrinkageGetTemplateTarget(loginService.activeUser.token, Target);
                if (tmpVal.Data != null)
                {
                    var contentType = new MemoryStream(tmpVal.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", "TemplateTarget_" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + ".xlsx" , streamRef);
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

                            SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget tmp = new();

                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                tmp.SiteCode = worksheet.Cell("A" + tmpVal).Value.ToString().Substring(0,5);
                                tmp.SiteName = MasterSite.Where(x => x.SiteCode == worksheet.Cell("A" + tmpVal).Value.ToString().Substring(0, 5)).FirstOrDefault()?.SiteName ?? string.Empty;
                                tmp.Month = Convert.ToInt32(worksheet.Cell("B" + tmpVal).Value.ToString());
                                tmp.Year = Convert.ToInt32(worksheet.Cell("C" + tmpVal).Value.ToString());
                                tmp.DalkotCode = MasterDalkot.Where(x => x.DalkotName == worksheet.Cell("D" + tmpVal).Value.ToString()).FirstOrDefault()?.DalkotCode ?? string.Empty;
                                tmp.DalkotName = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmp.RMName = worksheet.Cell("E" + tmpVal).Value.ToString();
                                tmp.KorwilName = worksheet.Cell("F" + tmpVal).Value.ToString();
                                tmp.DCLogName = worksheet.Cell("G" + tmpVal).Value.ToString();
                                tmp.TargetKnownLossValue = Convert.ToDecimal(worksheet.Cell("H" + tmpVal).Value.ToString());
                                tmp.TargetUnknownLossValue = Convert.ToDecimal(worksheet.Cell("I" + tmpVal).Value.ToString());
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

        private async void DownloadTarget()
        {
            isLoading = true;

            try
            {
                QueryModel<SupplyChainApplication.Shared.MainModel.Shrinkage.ShrinkageTarget> Target = new();
                Target.Data = new();

                var tmpVal = await ShrinkageServices.ShrinkageGetTargetDownload(loginService.activeUser.token, Target);
                if (tmpVal.Data != null)
                {
                    var contentType = new MemoryStream(tmpVal.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", "Target_" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + ".xlsx", streamRef);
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

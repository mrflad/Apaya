using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.AutoWave;


namespace SupplyChainApplication.Client.Pages.AutoWave
{
    public partial class AutoWaveOutstanding : ComponentBase
    {
        List<AutoWaveHeader> FileResult = new List<AutoWaveHeader>();
        List<AutoWaveStatus> Status = new List<AutoWaveStatus>();
        private bool isLoading = false;
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        IJSObjectReference _jsModule;
        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;
        private int fundReturnPageActive = 0;
        private string advanceFilterOperandi = "AND";
        private List<fundReturnFilterValue> advanceFilter = new();
        private bool isAdvancedFilterActive { get; set; } = false;
        int Year = DateTime.Now.Year;

        public class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ELogBook/SummaryLogBookPages.razor.js");
            fuelStockPageActive = 1;
            await GetAutoWaveHeaderPageTotal("");
            await LoadData(fuelStockPageActive, "");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/AutoWaveOutstanding")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/AutoWaveOutstanding")).moduleId);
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
                //alertMessage = ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async Task GetAutoWaveHeaderPageTotal(string filter)
        {
            try
            {
                AutoWaveHeader AutoWaveHeader = new();
                AutoWaveHeader.LocationCode = loginService.activeUser.location;


                QueryModel<AutoWaveData> AutoWaveData = new QueryModel<AutoWaveData>();
                AutoWaveData.Data = new AutoWaveData();
                AutoWaveData.Data.AutoWaveHeader = AutoWaveHeader;
                AutoWaveData.Data.Condition = filter;

                var restRow = await AutoWaveServices.GetAutoWaveHeaderPageTotal(loginService.activeUser.token, AutoWaveData);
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

            AutoWaveHeader AutoWaveHeader = new();
            AutoWaveHeader.LocationCode = loginService.activeUser.location;

            QueryModel<AutoWaveData> AutoWaveData = new QueryModel<AutoWaveData>();
            AutoWaveData.Data = new AutoWaveData();
            AutoWaveData.Data.AutoWaveHeader = AutoWaveHeader;
            AutoWaveData.Data.PageNumber = PageNumber;
            AutoWaveData.Data.Condition = filter;

            var data = await AutoWaveServices.GetAutoWaveHeaderPage(loginService.activeUser.token, AutoWaveData);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }


            Status.Clear();
            QueryModel<string> TmpVal = new QueryModel<string>();
            TmpVal.Data = string.Empty;

            var restRow = await AutoWaveServices.GetAutoWaveStatus(loginService.activeUser.token, TmpVal);
            Status = restRow.Data;

            StateHasChanged();
        }

        private async Task GetDetail(string id)
        {
            string priv = "VW";
            navigate.NavigateTo($"/AutoWaveDetail/{id}");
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
                    if (fil.type.Equals("IdCode"))
                    {
                        compileCond += $"IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Type"))
                    {
                        string val = string.Empty;
                        if (fil.value.ToLower() == "wave")
                        {
                            val = "2";
                        }
                        else if (fil.value.ToLower() == "split & wave")
                        {
                            val = "1";
                        }
                        else if (fil.value.ToLower() == "split")
                        {
                            val = "3";
                        }

                        compileCond += $"Type LIKE \'%{val}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("InternalLaunchNum"))
                    {
                        compileCond += $"InternalLaunchNum LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Status"))
                    {

                        var statusIds = Status.Where(x => x.StatusName.Contains(fil.value, StringComparison.OrdinalIgnoreCase)).Select(x => x.IdStatus).ToList();

                        compileCond += $" IdStatus IN ({string.Join(",", statusIds)}) {advanceFilterOperandi} ";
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
                        if (fil.type.Equals("IdCode"))
                        {
                            compileCond += $"IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Type"))
                        {
                            string val = string.Empty;
                            if (fil.value.ToLower() == "wave")
                            {
                                val = "2";
                            }
                            else if (fil.value.ToLower() == "split & wave")
                            {
                                val = "1";
                            }
                            else if (fil.value.ToLower() == "split")
                            {
                                val = "3";
                            }

                            compileCond += $"Type LIKE \'%{val}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("InternalLaunchNum"))
                        {
                            compileCond += $"InternalLaunchNum LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Status"))
                        {
                            var statusIds = Status.Where(x => x.StatusName.Contains(fil.value, StringComparison.OrdinalIgnoreCase)).Select(x => x.IdStatus).ToList();

                            compileCond += $" IdStatus IN ({string.Join(",", statusIds)}) {advanceFilterOperandi} ";
                        }
                        
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await GetAutoWaveHeaderPageTotal(compileCond);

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

                await GetAutoWaveHeaderPageTotal("");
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

        private async Task DownloadAutoWave()
        {
            isLoading = true;

            try
            {
                QueryModel<AutoWaveHeader> dataTmp = new();
                dataTmp.Data = new();
                dataTmp.Data.LocationCode = loginService.activeUser.location;
                dataTmp.Data.AuditDateTime = new DateTime(Year, 1, 1);

                var data = await AutoWaveServices.GetAutoWaveDownload(loginService.activeUser.token, dataTmp);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "ExportAutoWave_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", data.ErrorMessage.ToString());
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

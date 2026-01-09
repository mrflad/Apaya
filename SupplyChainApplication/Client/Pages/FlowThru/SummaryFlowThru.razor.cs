using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.FlowThru;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using SupplyChainApplication.Client.Services.FlowThru;
using SupplyChainApplication.Client.Services.ImportTrackingV2;
using SupplyChainApplication.Client.Services.CrossDock;

namespace SupplyChainApplication.Client.Pages.FlowThru
{
    public partial class SummaryFlowThru : ComponentBase
    {
        public List<ModelFlowThruHeaderPO> FileResult = new List<ModelFlowThruHeaderPO>();
        private List<ImportRequestVendorResultV2> ImportRequestVendorResult = new List<ImportRequestVendorResultV2>();
        private List<fundReturnFilterValue> advanceFilter = new();
        private Dictionary<string, bool> StatusGeneral = new();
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


        public class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }

        private string pageActive = string.Empty;

        public class FlowThruPageState
        {
            public int fuelStockPageActive { get; set; }
            public int fundReturnPageActive { get; set; }
            public bool isAdvancedFilterActive { get; set; }
            public List<fundReturnFilterValue> advanceFilter { get; set; } = new();
            public string advanceFilterOperandi { get; set; } = "AND";
            public string pageActive { get; set; } = string.Empty;
        }



        //protected override async Task OnInitializedAsync()
        //{
        //    isLoading = true;
        //    await GetPriv();
        //    _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ELogBook/SummaryLogBookPages.razor.js");
        //    fuelStockPageActive = 1;
        //    await FlowThruGetHeaderPOTotalRow("");
        //    await LoadData(fuelStockPageActive, "");

        //    isLoading = false;
        //}
        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();

            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>(
                "import", "./Pages/ELogBook/SummaryLogBookPages.razor.js"
            );

            var paginationStateJson = sessionStorage.GetItem<string>("paginationState");

            if (!string.IsNullOrEmpty(paginationStateJson))
            {
                LoadPaginationState();

                if (pageActive == "SummaryFlowThru")
                {
                    // restore filter kalau memang active & valid
                    if (isAdvancedFilterActive && advanceFilter.Any(x => !string.IsNullOrWhiteSpace(x.type)))
                    {
                        await fundReturnAdvanceFilterPaginationState();
                    }
                    else
                    {
                        fuelStockPageActive = fuelStockPageActive <= 0 ? 1 : fuelStockPageActive;
                        await FlowThruGetHeaderPOTotalRow("");
                        await LoadData(fuelStockPageActive, "");
                    }
                }
                else
                {
                    // state milik page lain → reset
                    resetFundReturnFilterLocalOnly(); // bikin helper reset tanpa load (opsional)
                    fuelStockPageActive = 1;
                    await FlowThruGetHeaderPOTotalRow("");
                    await LoadData(1, "");
                }
            }
            else
            {
                fuelStockPageActive = 1;
                await FlowThruGetHeaderPOTotalRow("");
                await LoadData(1, "");
            }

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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/SummaryFlowThru")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/SummaryFlowThru")).moduleId);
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


            QueryModel<ModelFlowThruHeaderPO> FlowThruData = new QueryModel<ModelFlowThruHeaderPO>();
            FlowThruData.Data = new ModelFlowThruHeaderPO();
            FlowThruData.Data.IdStatus = 0;
            FlowThruData.Data.PageNumber = PageNumber;
            FlowThruData.Data.Condition = filter;


            var data = await FlowThruServices.FlowThruGetHeaderPO(loginService.activeUser.token, FlowThruData);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }



            await CheckVendor();
            await CheckStatusGeneral();

            StateHasChanged();
        }

        private async Task CheckStatusGeneral()
        {
            try
            {
                foreach (var valData in FileResult)
                {
                    QueryModel<ModelFlowThruHeaderPO> FlowThruData = new QueryModel<ModelFlowThruHeaderPO>();
                    FlowThruData.Data = new ModelFlowThruHeaderPO();
                    FlowThruData.Data.DocumentNo = valData.DocumentNo;

                    var data = await FlowThruServices.FlowThruGetCheckStatusAll(loginService.activeUser.token, FlowThruData);
                    if (data.Data != null)
                    {
                        StatusGeneral.Add(valData.DocumentNo, data.Data);
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();

        }

        private async Task FlowThruGetHeaderPOTotalRow(string filter)
        {
            try
            {
                QueryModel<ModelFlowThruHeaderPO> FlowThruData = new QueryModel<ModelFlowThruHeaderPO>();
                FlowThruData.Data = new ModelFlowThruHeaderPO();
                FlowThruData.Data.IdStatus = 0;
                FlowThruData.Data.Condition = filter;

                var restRow = await FlowThruServices.FlowThruGetHeaderPOTotalRow(loginService.activeUser.token, FlowThruData);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task CheckVendor()
        {
            try
            {
                foreach (var data in FileResult.GroupBy(x => x.SourceofSupplied))
                {
                    QueryModel<ImportDataV2> Vendor = new QueryModel<ImportDataV2>();
                    Vendor.Data = new ImportDataV2();
                    Vendor.Data.ImportHeader.IdVendor = data.Key;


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
        }

        private void GetDetail(string id)
        {
            SavePaginationState();
            navigate.NavigateTo($"/DetailFlowThru/{id}");
        }

        private async Task DownloadAsync()
        {
            isLoading = true;
            try
            {
                if (IsDownloadDisabled)
                {
                    ErrorMessage = "Invalid date range! Ensure the range is within 30 days.";
                }
                else
                {
                    QueryModel<ModelFlowThruHeaderPO> FlowThruData = new QueryModel<ModelFlowThruHeaderPO>();
                    FlowThruData.Data = new ModelFlowThruHeaderPO();
                    FlowThruData.Data.RepsysDateFrom = FromDate;
                    FlowThruData.Data.RepsysDateTo = EndDate;

                    var data = await FlowThruServices.FlowThruGetDownloadAll(loginService.activeUser.token, FlowThruData);
                    if (data.Data != null)
                    {
                        var contentType = new MemoryStream(data.Data);
                        using var streamRef = new DotNetStreamReference(stream: contentType);
                        string filename = "FlowThruData" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                        await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                    }
                    else
                    {
                        alertMessage = data.ErrorMessage.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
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
                    if (fil.type.Equals("DocumentNo"))
                    {
                        compileCond += $"DocumentNo LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Category Name"))
                    {
                        compileCond += $"CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("RepsysDate"))
                    {
                        compileCond += $"RepsysDate LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
            SavePaginationState();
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
                        if (fil.type.Equals("DocumentNo"))
                        {
                            compileCond += $"DocumentNo LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Category Name"))
                        {
                            compileCond += $"CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("RepsysDate"))
                        {
                            compileCond += $"RepsysDate LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await FlowThruGetHeaderPOTotalRow(compileCond);
                    SavePaginationState();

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

                await FlowThruGetHeaderPOTotalRow("");
                await LoadData(1, "");

                isLoading = false;
                advanceFilter.Clear();
                advanceFilter.Add(new());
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

        private void SavePaginationState()
        {
            try
            {
                FlowThruPageState state = new()
                {
                    fuelStockPageActive = fuelStockPageActive,
                    fundReturnPageActive = fundReturnPageActive,
                    isAdvancedFilterActive = isAdvancedFilterActive,
                    advanceFilter = advanceFilter,
                    advanceFilterOperandi = advanceFilterOperandi,
                    pageActive = "SummaryFlowThru"
                };

                var json = System.Text.Json.JsonSerializer.Serialize(state);
                sessionStorage.SetItem("paginationState", json);
            }
            catch { }
        }

        private void LoadPaginationState()
        {
            try
            {
                var json = sessionStorage.GetItem<string>("paginationState");
                if (!string.IsNullOrEmpty(json))
                {
                    var state = System.Text.Json.JsonSerializer.Deserialize<FlowThruPageState>(json);

                    fuelStockPageActive = state.fuelStockPageActive;
                    fundReturnPageActive = state.fundReturnPageActive;
                    isAdvancedFilterActive = state.isAdvancedFilterActive;
                    advanceFilter = state.advanceFilter ?? new();
                    advanceFilterOperandi = state.advanceFilterOperandi;
                    pageActive = state.pageActive;
                }
            }
            catch { }
        }

        private async Task fundReturnAdvanceFilterPaginationState()
        {
            isAdvancedFilterActive = true;
            isLoading = true;

            string compileCond = "WHERE ";

            foreach (var fil in advanceFilter)
            {
                if (fil.type.Equals("DocumentNo"))
                    compileCond += $"DocumentNo LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                else if (fil.type.Equals("Category Name"))
                    compileCond += $"CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                else if (fil.type.Equals("RepsysDate"))
                    compileCond += $"RepsysDate LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
            }

            compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));

            await LoadData(fuelStockPageActive <= 0 ? 1 : fuelStockPageActive, compileCond);
            await FlowThruGetHeaderPOTotalRow(compileCond);

            SavePaginationState();
            isLoading = false;
            StateHasChanged();
        }

        private void resetFundReturnFilterLocalOnly()
        {
            isAdvancedFilterActive = false;
            advanceFilter.Clear();
            advanceFilterOperandi = "AND";

            fuelStockPageActive = 1;
            fundReturnPageActive = 1;

            pageActive = string.Empty;
        }


    }

}

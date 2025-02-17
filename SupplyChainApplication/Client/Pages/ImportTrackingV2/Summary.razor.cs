using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;


namespace SupplyChainApplication.Client.Pages.ImportTrackingV2
{
    public partial class Summary : ComponentBase
    {
        public List<ImportPIDataV2> FileResult = new List<ImportPIDataV2>();
        List<ImportPIHeaderTrackingV2> StatusResult = new List<ImportPIHeaderTrackingV2>();
        List<ImportMasterStatusV2> ImportMasterStatus = new List<ImportMasterStatusV2>();
        CategoryResponse CategoryResponse = new CategoryResponse();

        public List<ImportHeaderV2> FileResultHeader = new List<ImportHeaderV2>();
        public bool showModal = false;
        private bool isModalVisible = false;
        private string incidentAccidentFilterType { get; set; } = string.Empty;
        private string incidentAccidentFilterValue { get; set; } = string.Empty;
        private bool incidentAccidentFilterActive = false;
        bool isDivVisible = false;
        int deleteId;
        public string? alertMessage;
        private string Remark = string.Empty;
        private bool isLoading = false;

        IJSObjectReference _jsModule;

        private List<fundReturnFilterValue> advanceFilter = new();

        private bool isAdvancedFilterActive { get; set; } = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private string pageActive = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        List<ImportPOHeaderV2> ImportPOHeaderData = new List<ImportPOHeaderV2>();
        int IdPITemp = 0;



        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ImportTrackingV2/Summary.razor.js");
            await GetMasterStatus();
            await GetCategoryMD();

            var paginationStateJson = sessionStorage.GetItem<string>("paginationState");

            if (!string.IsNullOrEmpty(paginationStateJson))
            {
                LoadPaginationState();

                if (pageActive == "SummaryImport")
                {
                    if (advanceFilter.Count != 0)
                    {

                        await fundReturnAdvanceFilterPaginationState();
                    }
                    else
                    {
                        await GetImportPIHeaderTotalRow("");
                        await LoadData(fuelStockPageActive, "");
                    }
                }
                else
                {
                    resetPagination();
                    advanceFilter.Clear();
                    fuelStockPageActive = 1;
                    await GetImportPIHeaderTotalRow("");
                    await LoadData(fuelStockPageActive, "");
                }
            }
            else
            {
                fuelStockPageActive = 1;
                await GetImportPIHeaderTotalRow("");
                await LoadData(fuelStockPageActive,"");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/SummaryImport")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/SummaryImport")).moduleId);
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

        private async Task GetCategoryMD()
        {
            CategoryResponse = new();

            var data = await loginService.GetUserCategoryMD(loginService.activeUser.token);
            if (data.Data != null)
            {
                CategoryResponse = data.Data;
            }

            StateHasChanged();
        }

        private async Task LoadData(int PageNumber, string filter)
        {
            FileResult.Clear();
            QueryModel<ImportPIDataV2> ImportData = new QueryModel<ImportPIDataV2>();
            ImportData.Data = new ImportPIDataV2();
            ImportData.Data.IdStatusRequest = "0";
            ImportData.Data.PageNumber = PageNumber;
            ImportData.Data.Condition = filter;

            foreach (var val in CategoryResponse.Data)
            {
                ImportPIDetailV2 tmp = new ImportPIDetailV2();
                tmp.IdCategory = val.CategoryId;
                ImportData.Data.ImportPIDetail.Add(tmp);
            }

            var data = await ImportTrackingServices.GetImportPIHeader(loginService.activeUser.token, ImportData);
            if (data.Data != null)
            {
                foreach (var val in data.Data)
                {
                    val.ImportPIHeader.StatusName = ImportMasterStatus.Where(x => x.IdStatus == val.ImportPIHeader.IdStatus).FirstOrDefault().StatusName;
                }

                FileResult = data.Data;
            }

            StateHasChanged();
        }

        private async Task GetImportPIHeaderTotalRow(string filter)
        {
            try
            {
                QueryModel<ImportPIDataV2> ImportData = new QueryModel<ImportPIDataV2>();
                ImportData.Data = new ImportPIDataV2();
                ImportData.Data.IdStatusRequest = "0";
                ImportData.Data.Condition = filter;

                foreach (var val in CategoryResponse.Data)
                {
                    ImportPIDetailV2 tmp = new ImportPIDetailV2();
                    tmp.IdCategory = val.CategoryId;
                    ImportData.Data.ImportPIDetail.Add(tmp);
                }

                var restRow = await ImportTrackingServices.GetImportPIHeaderTotalRow(loginService.activeUser.token, ImportData);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task GetMasterStatus()
        {
            try
            {
                var restRow = await ImportTrackingServices.GetImportMasterStatus(loginService.activeUser.token);
                ImportMasterStatus = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private void GetDetail(string id)
        {
            SavePaginationState();
            navigate.NavigateTo($"/DetailProformaInvoiceSummary/{id}");
        }

        private async void GetImportTrackingPI(int id)
        {
            StatusResult.Clear();

            QueryModel<ImportPIHeaderTrackingV2> tracking = new QueryModel<ImportPIHeaderTrackingV2>();
            tracking.Data = new ImportPIHeaderTrackingV2();
            tracking.Data.IdImportPIHeader = id;

            var data = await ImportTrackingServices.GetImportPIHeaderTracking(loginService.activeUser.token, tracking);
            foreach (var item in data.Data)
            {
                if (item != null)
                {
                    StatusResult.Add(item);
                }
            }

            StateHasChanged();
        }

        private void HideModal()
        {
            showModal = false;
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
                    if (fil.type.Equals("VendorName"))
                    {
                        compileCond += $"pih.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("IdCode"))
                    {
                        compileCond += $"pih.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("SiteName"))
                    {
                        compileCond += $"pih.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("InvoiceNumber"))
                    {
                        compileCond += $"pih.InvoiceNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("CategoryName"))
                    {
                        compileCond += $"PID2.CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("StatusName"))
                    {
                        var status = ImportMasterStatus.Where(x => x.StatusName.ToLower().Contains(fil.value.ToLower())).FirstOrDefault()?.IdStatus;
                        if (status != null)
                        {
                            compileCond += $"pih.IdStatus = \'{status}\' {advanceFilterOperandi} ";
                        }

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
                        if (fil.type.Equals("VendorName"))
                        {
                            compileCond += $"pih.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("IdCode"))
                        {
                            compileCond += $"pih.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("SiteName"))
                        {
                            compileCond += $"pih.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("InvoiceNumber"))
                        {
                            compileCond += $"pih.InvoiceNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("CategoryName"))
                        {
                            compileCond += $"PID2.CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("StatusName"))
                        {
                            var status = ImportMasterStatus.Where(x => x.StatusName.ToLower().Contains(fil.value.ToLower())).FirstOrDefault()?.IdStatus;
                            if (status != null)
                            {
                                compileCond += $"pih.IdStatus = \'{status}\' {advanceFilterOperandi} ";
                            }

                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await GetImportPIHeaderTotalRow(compileCond);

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
                resetPagination();
                QueryModel<string> param = new();

                await GetImportPIHeaderTotalRow("");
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

        private async Task ImportExport()
        {
            isLoading = true;
            alertMessage = null;

            var data = await ImportTrackingServices.GetImportPIExport(loginService.activeUser.token);
            if (data.Data != null)
            {
                var contentType = new MemoryStream(data.Data);
                using var streamRef = new DotNetStreamReference(stream: contentType);
                string filename = "ExportDataImport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
            }
            else
            {
                alertMessage = data.ErrorMessage.ToString();
            }


            isLoading = false;
        }

        private async Task ImportExportCost()
        {
            isLoading = true;
            alertMessage = null;

            var data = await ImportTrackingServices.GetImportPIExportCost(loginService.activeUser.token);
            if (data.Data != null)
            {
                var contentType = new MemoryStream(data.Data);
                using var streamRef = new DotNetStreamReference(stream: contentType);
                string filename = "ExportDataImportCost_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
            }
            else
            {
                alertMessage = data.ErrorMessage.ToString();
            }


            isLoading = false;
        }

        private async Task ImportPIExportOutstanding()
        {
            isLoading = true;
            alertMessage = null;

            var data = await ImportTrackingServices.GetImportPIExportOutstanding(loginService.activeUser.token);
            if (data.Data != null)
            {
                var contentType = new MemoryStream(data.Data);
                using var streamRef = new DotNetStreamReference(stream: contentType);
                string filename = "ExportDataImportOutstanding_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
            }
            else
            {
                alertMessage = data.ErrorMessage.ToString();
            }


            isLoading = false;
        }

        private void resetPagination()
        {
            try
            {
                fuelStockPageActive = 1;
                fuelStockNumberofPages = 1;
                List<fundReturnFilterValue> advanceFilter = new();
                advanceFilterOperandi = "AND";
                fundReturnPageActive = 1;
                isAdvancedFilterActive = false;
                pageActive = string.Empty;
                sessionStorage.RemoveItem("paginationState");
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private void SavePaginationState()
        {
            try
            {
                ImportPageV2 paginationState = new();

                paginationState.fuelStockPageActive = fuelStockPageActive;
                paginationState.fundReturnPageActive = fundReturnPageActive;
                paginationState.isAdvancedFilterActive = isAdvancedFilterActive;
                paginationState.advanceFilter = advanceFilter;
                paginationState.advanceFilterOperandi = advanceFilterOperandi;
                paginationState.pageActive = "SummaryImport";

                string paginationStateJson = System.Text.Json.JsonSerializer.Serialize(paginationState);
                sessionStorage.SetItem("paginationState", paginationStateJson);
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private void LoadPaginationState()
        {
            try
            {
                var paginationStateJson = sessionStorage.GetItem<string>("paginationState");

                if (!string.IsNullOrEmpty(paginationStateJson))
                {
                    var paginationState = System.Text.Json.JsonSerializer.Deserialize<ImportPageV2>(paginationStateJson);

                    fuelStockPageActive = paginationState.fuelStockPageActive;
                    fundReturnPageActive = paginationState.fundReturnPageActive;
                    isAdvancedFilterActive = paginationState.isAdvancedFilterActive;
                    advanceFilter = paginationState.advanceFilter;
                    advanceFilterOperandi = paginationState.advanceFilterOperandi;
                    pageActive = paginationState.pageActive;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task fundReturnAdvanceFilterPaginationState()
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
                    isAdvancedFilterActive = true;
                    isLoading = true;

                    string compileCond = "WHERE ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("VendorName"))
                        {
                            compileCond += $"pih.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("IdCode"))
                        {
                            compileCond += $"pih.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("SiteName"))
                        {
                            compileCond += $"pih.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("InvoiceNumber"))
                        {
                            compileCond += $"pih.InvoiceNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("CategoryName"))
                        {
                            compileCond += $"PID2.CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("StatusName"))
                        {
                            var status = ImportMasterStatus.Where(x => x.StatusName.ToLower().Contains(fil.value.ToLower())).FirstOrDefault()?.IdStatus;
                            if (status != null)
                            {
                                compileCond += $"pih.IdStatus = \'{status}\' {advanceFilterOperandi} ";
                            }

                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    await LoadData(fuelStockPageActive, compileCond);

                    await GetImportPIHeaderTotalRow(compileCond);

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


    }
}

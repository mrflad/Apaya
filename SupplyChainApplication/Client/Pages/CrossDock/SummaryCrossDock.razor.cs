using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.CrossDock;
using SupplyChainApplication.Client.Services.CrossDock;
using SupplyChainApplication.Client.Services.PurchaseImportServices;
using DocumentFormat.OpenXml.Wordprocessing;

namespace SupplyChainApplication.Client.Pages.CrossDock
{
    public partial class SummaryCrossDock : ComponentBase
    {
        public List<CrossDockHeader> FileResult = new List<CrossDockHeader>();
        // public List<ImportTracking> StatusResult = new List<ImportTracking>();
        private List<fundReturnFilterValue> advanceFilter = new();
        List<CrossDockHeaderTracking> CrossDockHeaderTracking = new List<CrossDockHeaderTracking>();
        List<CrossDockHeaderTR> TR = new List<CrossDockHeaderTR>();


        public string? alertMessage;
        public bool showModal = false;

        private List<int> selectedItems = new List<int>();
        private List<string?> yearList = new List<string?>();
        private bool isAdvancedFilterActive { get; set; } = false;

        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;
        private bool userChoice;
        private bool isLoading = false;
        private bool firstClick = false;
        private bool firstClickOTS = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;


        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;

        IJSObjectReference _jsModule;

        string Remark = string.Empty;
        string yearChosed;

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
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/SummaryCrossDock.razor.js");
            fuelStockPageActive = 1;
            await GetCrossDockHeaderTotalRow("");
            await LoadData(fuelStockPageActive, "");
            isLoading = false;
        }

        private async Task GetCrossDockHeaderTotalRow(string filter)
        {
            try
            {
                QueryModel<CrossDockHeaderData> CrossDockHeaderData = new QueryModel<CrossDockHeaderData>();
                CrossDockHeaderData.Data = new CrossDockHeaderData();
                CrossDockHeaderData.Data.CrossDockHeader.FromSiteId = loginService.activeUser.location;
                CrossDockHeaderData.Data.CrossDockHeader.IdStatus = 0;
                CrossDockHeaderData.Data.Condition = filter;

                var restRow = await CrossDockServices.GetCrossDockSummaryTotalRow(loginService.activeUser.token, CrossDockHeaderData);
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

            int ayear = DateTime.Now.Year;
            int startYear = 2024;
            int Loopingan = ayear - startYear;
            for (int i = 0; i <= Loopingan; i++)
            {
                yearList.Add((startYear + i).ToString());
            }
            yearList = yearList.OrderByDescending(y => y).ToList();

            QueryModel<CrossDockHeaderData> CrossDockHeaderData = new QueryModel<CrossDockHeaderData>();
            CrossDockHeaderData.Data = new CrossDockHeaderData();
            CrossDockHeaderData.Data.CrossDockHeader.FromSiteId = loginService.activeUser.location;
            CrossDockHeaderData.Data.CrossDockHeader.IdStatus = 0;
            CrossDockHeaderData.Data.PageNumber = PageNumber;
            CrossDockHeaderData.Data.Condition = filter;



            var data = await CrossDockServices.GetCrossDockSummary(loginService.activeUser.token, CrossDockHeaderData);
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/SummaryCrossDock")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/SummaryCrossDock")).moduleId);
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

        private async Task GetTrackingStatus(int Id, string FromSiteId)
        {
            try
            {
                CrossDockHeaderTracking.Clear();
                QueryModel<CrossDockHeaderData> CrossDockTracking = new QueryModel<CrossDockHeaderData>();
                CrossDockTracking.Data = new CrossDockHeaderData();
                CrossDockTracking.Data.CrossDockHeader.Id = Id;
                CrossDockTracking.Data.CrossDockHeader.FromSiteId = FromSiteId;

                var dataTracking = await CrossDockServices.GetCrossDockHeaderTracking(loginService.activeUser.token, CrossDockTracking);
                if (dataTracking.Data != null)
                {
                    CrossDockHeaderTracking = dataTracking.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task GetTR(int Id, string FromSiteId)
        {
            try
            {
                TR.Clear();
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();
                dataDetail.Data.CrossDockHeader.Id = Id;
                dataDetail.Data.CrossDockHeader.FromSiteId = FromSiteId;

                var result = await CrossDockServices.GetCrossDockHeaderTR(loginService.activeUser.token, dataDetail);
                if (result.Data != null)
                {
                    TR = result.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void ShowModal()
        {
            showModal = true;
        }

        private void HideModal()
        {
            showModal = false;
        }

        private async Task GetDetail(string id, string FromSiteId)
        {
            string priv = "VW";
            navigate.NavigateTo($"/KoliSummaryDetail/{id}/{FromSiteId}/{priv}");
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
                    if (fil.type.Equals("IdSystem"))
                    {
                        compileCond += $"chd.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Tanggal Pembuatan"))
                    {
                        compileCond += $"chd.CreateDate LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Penerima"))
                    {
                        compileCond += $"chd.FromSiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Pengirim"))
                    {
                        compileCond += $"chd.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Tujuan"))
                    {
                        compileCond += $"chd.ToSiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Status"))
                    {
                        compileCond += $"cds.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("SuratJalan"))
                    {
                        compileCond += $"chd.NoLMVendor LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("NoTR"))
                    {
                        compileCond += $"tr.NoTR LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
                        if (fil.type.Equals("IdSystem"))
                        {
                            compileCond += $"chd.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Tanggal Pembuatan"))
                        {
                            compileCond += $"chd.CreateDate LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Penerima"))
                        {
                            compileCond += $"chd.FromSiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Pengirim"))
                        {
                            compileCond += $"chd.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Tujuan"))
                        {
                            compileCond += $"chd.ToSiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Status"))
                        {
                            compileCond += $"cds.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("SuratJalan"))
                        {
                            compileCond += $"chd.NoLMVendor LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("NoTR"))
                        {
                            compileCond += $"tr.NoTR LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await GetCrossDockHeaderTotalRow(compileCond);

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

                await GetCrossDockHeaderTotalRow("");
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

        private async Task klikDownload()
        {
            firstClick = !firstClick;
            StateHasChanged();
        }
        private async Task klikDownloadOTS()
        {
            firstClickOTS = !firstClickOTS;
            StateHasChanged();
        }

        private async Task DownloadAsync()
        {
            isLoading = true;
            try
            {
                QueryModel<CrossDockHeaderData> CrossDockHeaderData = new QueryModel<CrossDockHeaderData>();
                CrossDockHeaderData.Data = new CrossDockHeaderData();
                CrossDockHeaderData.Data.CrossDockHeader.FromSiteId = loginService.activeUser.location;

                var data = await CrossDockServices.GetCrossDockData(loginService.activeUser.token, CrossDockHeaderData);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "CrossDockData" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();

                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task DownloadAsyncGW()
        {
            isLoading = true;
            try
            {
                QueryModel<reqCrossDockDownloadReportYear> CrossDockHeaderData = new QueryModel<reqCrossDockDownloadReportYear>();
                CrossDockHeaderData.Data = new reqCrossDockDownloadReportYear();
                CrossDockHeaderData.Data.Year = yearChosed;
                CrossDockHeaderData.Data.IdCode = loginService.activeUser.location.ToString();

                var data = await CrossDockServices.CrossDockDownloadReportYear(loginService.activeUser.token, CrossDockHeaderData);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "CrossDockData" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();

                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }
        private async Task DownloadAsyncOTS()
        {
            isLoading = true;
            try
            {
                QueryModel<reqCrossDockDownloadReportYear> CrossDockHeaderData = new QueryModel<reqCrossDockDownloadReportYear>();
                CrossDockHeaderData.Data = new reqCrossDockDownloadReportYear();
                CrossDockHeaderData.Data.Year = yearChosed;
                CrossDockHeaderData.Data.IdCode = loginService.activeUser.location.ToString();

                var data = await CrossDockServices.CrossDockDownloadOTSReportYear(loginService.activeUser.token, CrossDockHeaderData);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "CrossDockData_Outstanding" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();

                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        void OnYearChanged(ChangeEventArgs e)
        {
            var selectedItem = e.Value?.ToString()?.Trim();
            yearChosed = e.Value.ToString();

        }
    }
}

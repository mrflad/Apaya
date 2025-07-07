using DocumentFormat.OpenXml.Office2016.Drawing.Command;
using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.StockBalancing;

namespace SupplyChainApplication.Client.Pages.StockBalancing
{
    public partial class StockBalancingData : ComponentBase
    {
        public List<StockBalancingV2Header> FileResult = new List<StockBalancingV2Header>();
        List<StockBalancingV2HeaderStore> StockBalancingV2HeaderStore = new();

        private List<fundReturnFilterValue> advanceFilter = new();
        private Dictionary<string, bool> StatusGeneral = new();
        public string? alertMessage;
        public bool showModal = false;

        private bool isAdvancedFilterActive { get; set; } = false;

        private bool isLoading = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;

        IJSObjectReference _jsModule;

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
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ELogBook/SummaryLogBookPages.razor.js");
            fuelStockPageActive = 1;
            await StockBalancingGetUIHeaderTotalRow("");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/StockBalancingData")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/StockBalancingData")).moduleId);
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

            QueryModel<StockBalancingV2Header> StockBalancingHeader = new QueryModel<StockBalancingV2Header>();
            StockBalancingHeader.Data = new StockBalancingV2Header();
            StockBalancingHeader.Data.PageNumber = PageNumber;
            StockBalancingHeader.Data.Condition = filter;


            var data = await StockBalancing.StockBalancingV2GetHeader(loginService.activeUser.token, StockBalancingHeader);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }


            if (FileResult.Count() != 0)
            {
                List<StockBalancingV2HeaderStore> ValDataHeaderStore = new();
                foreach (var tmp in FileResult)
                {
                    StockBalancingV2HeaderStore tmpHeader = new();
                    tmpHeader.StockBalancingHeaderId = tmp.StockBalancingHeaderId;
                    ValDataHeaderStore.Add(tmpHeader);
                }

                if (ValDataHeaderStore.Count() != 0)
                {
                    QueryModel<List<StockBalancingV2HeaderStore>> tmpData = new QueryModel<List<StockBalancingV2HeaderStore>>();
                    tmpData.Data = new List<StockBalancingV2HeaderStore>();
                    tmpData.Data = ValDataHeaderStore;

                    var valTmp = await StockBalancing.StockBalancingV2GetHeaderStoreStatus(loginService.activeUser.token, tmpData);
                    if (valTmp.Data != null)
                    {
                        StockBalancingV2HeaderStore = valTmp.Data;
                    }
                }
            }



            StateHasChanged();
        }

        private async Task StockBalancingGetUIHeaderTotalRow(string filter)
        {
            try
            {
                QueryModel<StockBalancingV2Header> StockBalancingHeader = new QueryModel<StockBalancingV2Header>();
                StockBalancingHeader.Data = new StockBalancingV2Header();
                StockBalancingHeader.Data.Condition = filter;

                var restRow = await StockBalancing.StockBalancingV2GetHeaderTotalRow(loginService.activeUser.token, StockBalancingHeader);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task Detail(int StockBalancingHeaderId)
        {
            //isLoading = true;
            //StockBalancingDetail.Clear();

            //QueryModel<StockBalancingDetail> tmp = new QueryModel<StockBalancingDetail>();
            //tmp.Data = new StockBalancingDetail();
            //tmp.Data.StockBalancingHeaderId = StockBalancingHeaderId;

            //var data = await StockBalancing.StockBalancingGetUIDetailByHeaderId(loginService.activeUser.token, tmp);
            //if (data.Data != null)
            //{
            //    StockBalancingDetail = data.Data;
            //}
            //isLoading = false;
            //StateHasChanged();
        }

        private async Task GetDetail(string id)
        {
            navigate.NavigateTo($"/StockBalancingDataDetail/{id}");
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
                        compileCond += $"IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("CategoryName"))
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
                            compileCond += $"IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("CategoryName"))
                        {
                            compileCond += $"CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("RepsysDate"))
                        {
                            compileCond += $"FORMAT(RepsysDate, 'dd-MM-yyyy') LIKE '%{fil.value}%' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await StockBalancingGetUIHeaderTotalRow(compileCond);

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

                await StockBalancingGetUIHeaderTotalRow("");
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

        private async Task DownloadAsync()
        {
            isLoading = true;
            try
            {
                QueryModel<string> tmp = new QueryModel<string>();
                tmp.Data = string.Empty;

                var data = await StockBalancing.StockBalancingGetV2DownloadData(loginService.activeUser.token, tmp);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "StockBalancingData" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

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
    }
}

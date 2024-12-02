using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Services.ElogBookServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.ELogBook;
using SupplyChainApplication.Shared.MainModel.Login;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace SupplyChainApplication.Client.Pages.ELogBook
{
    public partial class SummaryAllLogBook : ComponentBase
    {
        public string? alertMessage = "";
        List<LogBook> DataResult = new List<LogBook>();
        List<Status> DataStatus = new List<Status>();
        List<TypeData> DataType = new List<TypeData>();
        public List<LogBookTracking> LogBookTracking = new List<LogBookTracking>();
        LogBookData LogBookDetail = new LogBookData();
        private IJSObjectReference _jsModule;
        private bool isLoading = false;
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        string eventDate = string.Empty;
        string eventTime = string.Empty;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;
        private List<fundReturnFilterValue> advanceFilter = new();
        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool isAdvancedFilterActive { get; set; } = false;

        private DateTime FromDate { get; set; } = DateTime.Today;
        private DateTime EndDate { get; set; } = DateTime.Today;
        private string ErrorMessage { get; set; } = string.Empty;
        private bool IsDownloadDisabled => EndDate < FromDate || (EndDate - FromDate).TotalDays > 190;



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
            fuelStockNumberofPages = await GetfuelStockNumberofPages("");
            await LoadData("");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/DashboardLogBook")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/DashboardLogBook")).moduleId);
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

        private async Task LoadData(string FilterData)
        {
            try
            {
                DataResult.Clear();

                QueryModel<LogBookPagingFilter> data = new QueryModel<LogBookPagingFilter>();
                data.Data = new LogBookPagingFilter();
                data.Data.PageNumber = fuelStockPageActive;
                data.Data.Filter = FilterData;
                data.Data.IdStatus = 0;

                var resultdata = await LogBookServices.GetLogBookALL(data, loginService.activeUser.token);
                if (resultdata.Data != null)
                {
                    DataResult = resultdata.Data;
                }


                var resultdatastatus = await LogBookServices.GetLogBookStatus(loginService.activeUser.token);
                if (resultdatastatus.Data != null)
                { 
                    DataStatus = resultdatastatus.Data;
                }

                var resultdataType = await LogBookServices.GetType(loginService.activeUser.token);
                if (resultdataType.Data != null)
                {
                    DataType = resultdataType.Data;
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async Task GetDetailAsync(int Id, int IdSite)
        {
            isLoading = true;
            try
            {
                LogBookDetail = new LogBookData();
                var data = await LogBookServices.GetLogBookDetail(IdSite.ToString(), Id.ToString(), loginService.activeUser.token);
                if (data.Data != null)
                {
                    LogBookDetail = data.Data;
                    eventDate = LogBookDetail.LogBook.EventDate.ToString("dd-MM-yyyy");
                    eventTime = LogBookDetail.LogBook.EventTime.ToString("HH:mm:ss");
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
        }

        private async void GetLogBookTracking(int id, int idSite)
        {
            LogBookTracking.Clear();
            var data = await LogBookServices.GetLogBookTracking(idSite.ToString(), id.ToString(), loginService.activeUser.token); 
            if (data.Data != null)
            {
                foreach (var val in data.Data)
                {
                    if (val != null)
                    {
                        LogBookTracking.Add(val);
                    }
                }
            }

            StateHasChanged();
        }

        private async void DownloadFile(int id, int idSite)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                var data = await LogBookServices.GetLogBookFile(idSite.ToString(), id.ToString(), loginService.activeUser.token) ;
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data.fileContent);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", data.Data.FileName, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task<int?> GetfuelStockNumberofPages(string FilterData)
        {
            int? val = 0;
            try
            {
                QueryModel<LogBookPagingFilter> data = new QueryModel<LogBookPagingFilter>();
                data.Data = new LogBookPagingFilter();
                data.Data.Filter = FilterData;
                data.Data.IdStatus = 0;

                var restRow = await LogBookServices.GetLogBookALLTotalRow(data, loginService.activeUser.token);
                if (restRow.isSuccess)
                {
                    val = restRow.Data;
                }
               
            }
            catch (Exception ex) 
            {
                alertMessage = ex.Message.ToString();
            }
            return val;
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
                    if (fil.type.Equals("SiteName"))
                    {
                        compileCond += $"LB.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("TypeName"))
                    {
                        compileCond += $"LB.TypeName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("IdCode"))
                    {
                        compileCond += $"LB.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Status"))
                    {
                        compileCond += $"LB.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Created"))
                    {
                        compileCond += $"LB.CreatedBy LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                }

                compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                //compileCond = $"{activeUser.location}!_!" + compileCond;
                fuelStockPageActive = page;
                await LoadData(compileCond);

            }
            else
            {
                fuelStockPageActive = page;
                await LoadData("");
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
                        if (fil.type.Equals("SiteName"))
                        {
                            compileCond += $"LB.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("TypeName"))
                        {
                            compileCond += $"LB.TypeName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("IdCode"))
                        {
                            compileCond += $"LB.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Status"))
                        {
                            compileCond += $"LB.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Created"))
                        {
                            compileCond += $"LB.CreatedBy LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(compileCond);

                    fuelStockNumberofPages = await GetfuelStockNumberofPages( compileCond);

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

                fuelStockNumberofPages = await GetfuelStockNumberofPages("");
                await LoadData("");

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

        private async Task DownloadAsync()
        {
            isLoading = true;
            try
            {
                if (IsDownloadDisabled)
                {
                    ErrorMessage = "Invalid date range! Ensure the range is within 90 days.";
                }
                else
                {
                    QueryModel<LogBook> LogBookTmp = new QueryModel<LogBook>();
                    LogBookTmp.Data = new LogBook();
                    LogBookTmp.Data.EventDate = FromDate;
                    LogBookTmp.Data.EventTime = EndDate;

                    var data = await LogBookServices.GetLogBookExportALL(LogBookTmp, loginService.activeUser.token);
                    if (data.Data != null)
                    {
                        var contentType = new MemoryStream(data.Data);
                        using var streamRef = new DotNetStreamReference(stream: contentType);
                        string filename = "LogBookData" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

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


    }
}

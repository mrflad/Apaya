using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Services.ElogBookServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.ELogBook;
using SupplyChainApplication.Shared.MainModel.Login;
using System.ComponentModel;
using System.Data;
using System.Reflection.PortableExecutable;
using System.Runtime.Intrinsics.Arm;
using System.Threading.Tasks;


namespace SupplyChainApplication.Client.Pages.ELogBook
{
    public partial class OTSLogBook : ComponentBase
    {
        public string? alertMessage = "";
        public string? alertMessageProcess = "";
        List<LogBook> DataResult = new List<LogBook>();
        LogBookData LogBookDetail = new LogBookData();
        SiteArea SiteArea = new SiteArea();
        List<CategoryDetail> CategoryDetail = new List<CategoryDetail>();
        List<CategoryHeader> CategoryHeader = new List<CategoryHeader>();
        List<Division> Division = new List<Division>();
        List<EventOption> EventOption = new List<EventOption>();
        List<Location> Location = new List<Location>();
        List<InformationSource> InformationSource = new List<InformationSource>();
        List<Position> Position = new List<Position>();
        List<TypeData> TypeData = new List<TypeData>();
        public List<LogBookTracking> LogBookTracking = new List<LogBookTracking>();
        private bool isModalVisible = false;

        private bool userChoice;
        private bool remarkReject = false;
        private bool isConfirmButtonClicked = false;
        private string alertMessageRemark = string.Empty;
        string Remark = string.Empty;
        private bool isLoading = false;
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        int IdInformationSource = 0;
        int IdPosition = 0;
        int IdDivision = 0;
        int IdType = 0;
        int IdCategoryHeader = 0;
        int IdCategoryDetail = 0;
        int IdEventOptions = 0;
        int IdLocation = 0;
        DateTime EventDate = DateTime.Now;
        DateTime EventTime = DateTime.Now;
        private IJSObjectReference _jsModule;
        private bool showToast = false;
        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;
        private List<fundReturnFilterValue> advanceFilter = new();
        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool isAdvancedFilterActive { get; set; } = false;
        int IdSiteData = 0; //harus diganti

        public class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }



        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            if (loginService.activeUser.location != string.Empty)
            {
                IdSiteData = Convert.ToInt32(loginService.activeUser.location);
                //SiteNameData = loginService.locationName;
            }
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ELogBook/OTSLogBook.razor.js");
            fuelStockPageActive = 1;
            fuelStockNumberofPages = await GetfuelStockNumberofPages("", IdSiteData);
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
                data.Data.IdStatus = 1;
                data.Data.IdSite = IdSiteData;

                var resultdata = await LogBookServices.GetLogBook(data, loginService.activeUser.token);
                if (resultdata.Data != null)
                {
                    DataResult = resultdata.Data;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async void GetDataDetail(int Id)
        {
            isLoading = true;
            try
            {
                CategoryDetail.Clear();
                CategoryHeader.Clear();
                TypeData.Clear();
                Division.Clear();
                Position.Clear();
                InformationSource.Clear();
                EventOption.Clear();
                Location.Clear();
                alertMessageProcess = "";
                Remark = string.Empty;

                await GetSiteArealAsync(IdSiteData);
                await GetTypeDataAsync();
                await GetCategoryHeaderAsync("4");
                await GetCategoryDetailAsync("27");
                await GetDivisionAsync(IdEventOptions);
                await GetPositionAsync(IdEventOptions);
                await GetEventOptionAsync();
                await GetInformationSourceAsync();
                await GetLocationAsync(SiteArea.Area.ToString());
                await GetDetailAsync(Id);
            }
            catch (Exception ex)
            { 
                alertMessage = ex.Message.ToString();
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task GetSiteArealAsync(int IdSiteData)
        {
            try
            {
                LogBookDetail = new LogBookData();
                var data = await LogBookServices.GetLogBookSiteArea(IdSiteData.ToString(), loginService.activeUser.token);
                if (data.Data != null)
                {
                    SiteArea = data.Data;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
        }

        private async Task GetDetailAsync(int Id)
        {
            try
            {
                LogBookDetail = new LogBookData();
                var data = await LogBookServices.GetLogBookDetail(IdSiteData.ToString(), Id.ToString(), loginService.activeUser.token);
                if (data.Data != null)
                {
                    LogBookDetail = data.Data;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
        }

        private async Task GetCategoryHeaderAsync(string Id)
        {
            try
            {
                CategoryHeader.Clear();
                var data = await LogBookServices.GetCategoryHeader(Id.ToString(), SiteArea.Area.ToString(), loginService.activeUser.token);
                if (data.Data != null)
                {
                    CategoryHeader = data.Data;
                    //IdCategoryHeader = CategoryHeader.Min(ch => ch.Id);
                    //GetCategoryDetailAsync(IdCategoryHeader.ToString());
                    StateHasChanged();
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
                StateHasChanged();
            }
           
        }

        private async Task GetCategoryDetailAsync(string Id)
        {
            try
            {
                CategoryDetail.Clear();
                var data = await LogBookServices.GetCategoryDetail(Id.ToString(), SiteArea.Area.ToString(), loginService.activeUser.token);
                if (data.Data != null)
                {
                    CategoryDetail = data.Data;
                    //IdCategoryDetail= CategoryDetail.Min(ch => ch.Id);
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            StateHasChanged();
        }

        private async Task GetDivisionAsync(int IdOption)
        {
            try
            {
                Division.Clear();
                var data = await LogBookServices.GetDivision(IdOption.ToString(), loginService.activeUser.token);
                if (data.Data != null)
                {
                    Division = data.Data;
                    //IdDivision = Division.Min(ch => ch.Id);
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            StateHasChanged();
        }

        private async Task GetEventOptionAsync()
        {
            try
            {
                EventOption.Clear();
                var data = await LogBookServices.GetEventOption(loginService.activeUser.token);
                if (data.Data != null)
                {
                    EventOption = data.Data;
                    //IdEventOptions = EventOption.Min(ch => ch.Id);
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
        }

        private async Task GetPositionAsync(int IdOption)
        {
            try
            {
                Position.Clear();
                var data = await LogBookServices.GetPosition(IdOption.ToString(), loginService.activeUser.token);
                if (data.Data != null)
                {
                    Position = data.Data;
                    //IdPosition = Position.Min(ch => ch.Id);
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            StateHasChanged();
        }

        private async Task GetTypeDataAsync()
        {
            try
            {
                TypeData.Clear();
                var data = await LogBookServices.GetType(loginService.activeUser.token);
                if (data.Data != null)
                {
                    TypeData = data.Data;
                    //IdType = TypeData.Min(ch => ch.Id);
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
        }

        private async Task GetLocationAsync(string Area)
        {
            try
            {
                Location.Clear();
                var data = await LogBookServices.GetLocation(Area, loginService.activeUser.token);
                if (data.Data != null)
                {
                    Location = data.Data;
                    //IdLocation = Location.Min(ch => ch.Id);
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            StateHasChanged();
        }

        private async Task GetInformationSourceAsync()
        {
            try
            {
                InformationSource.Clear();
                var data = await LogBookServices.GetInformationSource(loginService.activeUser.token);
                if (data.Data != null)
                {
                    InformationSource = data.Data;
                    //IdInformationSource = InformationSource.Min(ch => ch.Id);
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
        }

        private void OnChangeType(ChangeEventArgs e)
        {
            IdType = Convert.ToInt32(e.Value.ToString());
            GetCategoryHeaderAsync(IdType.ToString()) ;
        }

        private void OnChangeCategoryHeader(ChangeEventArgs e)
        {
            IdCategoryHeader = Convert.ToInt32(e.Value.ToString());
            GetCategoryDetailAsync(IdCategoryHeader.ToString());
        }

        private void OnChangeEventOption(ChangeEventArgs e)
        {
            IdEventOptions = Convert.ToInt32(e.Value.ToString());
            GetDivisionAsync(IdEventOptions);
            GetPositionAsync(IdEventOptions);
            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice, string remark)
        {
            alertMessageRemark = "";
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == true)
            {
                remarkReject = false;
                isModalVisible = false;
                await SaveDataAction(remark);
                //await LoadData("|*|");
            }

            if (userChoice == true && isConfirmButtonClicked == false && remark.Replace(" ", "") != "")
            {
                remarkReject = false;
                isModalVisible = false;
                await RejectDataAction(remark);
                //await LoadData("|*|");
            }
            else if (userChoice == true && isConfirmButtonClicked == false && remark.Replace(" ", "") == "")
            {
                isModalVisible = true;
                remarkReject = true;
                alertMessageRemark = "Catatan Harus diisi..!!";
            }


            if (userChoice == false)
            {
                remarkReject = false;
                isModalVisible = false;
                //await LoadData("|*|");
            }

            StateHasChanged();

        }

        private async Task SaveDataAction(string remark)
        {
            isLoading = true;
            QueryModel<LogBook> LogBook = new QueryModel<LogBook>();
            LogBook.Data = new LogBook();

            if (IdInformationSource != 0 && IdType != 0 && IdCategoryHeader != 0 && IdCategoryDetail != 0 && IdEventOptions != 0 && IdLocation != 0 && IdPosition != 0 && IdDivision != 0)
            {
                LogBook.Data.Id = LogBookDetail.LogBook.Id;
                LogBook.Data.IdSite = LogBookDetail.LogBook.IdSite;
                LogBook.Data.EventDate = EventDate;
                LogBook.Data.EventTime = EventTime;
                LogBook.Data.IdLocation = IdLocation;
                LogBook.Data.IdType = IdType;
                LogBook.Data.IdCategoryHeader = IdCategoryHeader;
                LogBook.Data.IdCategoryDetail = IdCategoryDetail;
                LogBook.Data.IdPosition = IdPosition;
                LogBook.Data.IdDivision = IdDivision;
                LogBook.Data.IdEventOption = IdEventOptions;
                LogBook.Data.Remark = remark;
                LogBook.Data.IdInformationSource = IdInformationSource;
                LogBook.userEmail = loginService.activeUser.userName;
                var result = await LogBookServices.UpdateLogBookClosed(LogBook, loginService.activeUser.token);
                if (result.isSuccess == true)
                {
                    alertMessageProcess = "";
                    await _jsModule.InvokeVoidAsync("closePreviewModal");
                    await LoadData("");
                }
                else
                {
                    alertMessage = result.ErrorMessage;
                }
            }
            else
            {
                ShowToast();
                alertMessageProcess = "Data tidak lengkap..!";
            }       
            isLoading = false;
            StateHasChanged();
        }

        private async Task RejectDataAction(string remark)
        {
            isLoading = true;

            QueryModel<LogBook> LogBook = new QueryModel<LogBook>();
            LogBook.Data = new LogBook();

            LogBook.Data.Id = LogBookDetail.LogBook.Id;
            LogBook.Data.IdSite = LogBookDetail.LogBook.IdSite;
            LogBook.Data.Remark = remark;
            LogBook.userEmail = loginService.activeUser.userName;
            var result = await LogBookServices.UpdateLogBookRejected(LogBook, loginService.activeUser.token);
            if (result.isSuccess == true)
            {
                await LoadData("");
            }
            else
            {
                alertMessage = result.ErrorMessage;
            }


            isLoading = false;
            StateHasChanged();
        }

        private void SaveDataAsync()
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;
            Remark = string.Empty;

            StateHasChanged();
        }

        private async void RejectDataAsync(int Id)
        {
            await GetDetailAsync(Id);

            if (LogBookDetail.LogBook != null)
            {
                isConfirmButtonClicked = false;
                isModalVisible = true;
                Remark = string.Empty;
            }
            else
            {
                alertMessage = "Data Null..!";
            }

            StateHasChanged();
        }

        private async void GetLogBookTracking(string id)
        {
            LogBookTracking.Clear();
            var data = await LogBookServices.GetLogBookTracking(IdSiteData.ToString(),id, loginService.activeUser.token);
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

        private async void DownloadFile(string id)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                var data = await LogBookServices.GetLogBookFile(IdSiteData.ToString(), id, loginService.activeUser.token);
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

        private void ShowToast()
        {
            showToast = true;
        }

        private void HideToast()
        {
            showToast = false;
        }

        private async Task<int?> GetfuelStockNumberofPages(string FilterData, int IdSite)
        {
            int? val = 0;
            try
            {
                QueryModel<LogBookPagingFilter> data = new QueryModel<LogBookPagingFilter>();
                data.Data = new LogBookPagingFilter();
                data.Data.Filter = FilterData;
                data.Data.IdStatus = 1;
                data.Data.IdSite = IdSite;

                var restRow = await LogBookServices.GetLogBookTotalRow(data, loginService.activeUser.token);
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
                        compileCond += $"LBTYPE.TypeName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("IdCode"))
                    {
                        compileCond += $"LB.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Status"))
                    {
                        compileCond += $"STATUS.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
					else if (fil.type.Equals("Created"))
					{
						compileCond += $"LP.AuditUsername LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
            isLoading = true;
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
                            compileCond += $"LBTYPE.TypeName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("IdCode"))
                        {
                            compileCond += $"LB.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Status"))
                        {
                            compileCond += $"STATUS.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
						else if (fil.type.Equals("Created"))
						{
							compileCond += $"LP.AuditUsername LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
						}
					}

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(compileCond);

                    fuelStockNumberofPages = await GetfuelStockNumberofPages(compileCond, IdSiteData);
                    StateHasChanged();
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Please Select Filter Type !");
                }
            }
            catch (Exception ex)
            {
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
            isLoading = false;
            StateHasChanged();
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

                fuelStockNumberofPages = await GetfuelStockNumberofPages("", IdSiteData);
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


    }
}

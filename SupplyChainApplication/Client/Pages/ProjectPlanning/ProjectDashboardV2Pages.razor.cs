using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Services.ProjectPlanningServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.ProjectPlanning;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Text.Json;

namespace SupplyChainApplication.Client.Pages.ProjectPlanning
{
    public partial class ProjectDashboardV2Pages : ComponentBase
    {

        public string? alertMessage;
        private bool isModalVisible = false;
        private bool isModalVisible2 = false;
        public List<ProjectHeader> FileResult = new List<ProjectHeader>();
        private List<ProjectTask> DetailTask = new List<ProjectTask>();
        List<MasterTask> MasterTask = new List<MasterTask>();
        List<MasterProject> MasterProject = new List<MasterProject>();
        List<MasterSite> MasterSite = new List<MasterSite>();
        private int selectedId = 1;
        private int idProject = 1;
        private int idSite = 1;
        private string Sitename = string.Empty;
        private string City = string.Empty;
        private DateTime projectStart;
        private DateTime projectEnd;
        private string Description = string.Empty;

        private bool userChoice;
        private bool userChoice2;
        private bool isConfirmButtonClicked = false;
        private bool isConfirmButtonClicked2 = false;
        int FlagData;
        int IdDetailFlag;
        private IJSObjectReference _jsModule;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;
        private List<fundReturnFilterValue> advanceFilter = new();
        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool isAdvancedFilterActive { get; set; } = false;

        bool boolReject = false;
        string Remark = string.Empty;
        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;

        private List<string> userPriv = new List<string>();
        private UserPrivileges privilegeDataParam = new();
        private bool isLoading = false;
        string Priv = string.Empty;


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ProjectPlanning/ProjectDashboardV2Pages.razor.js");
            var paginationStateJson = sessionStorage.GetItem<string>("paginationState");

            if (!string.IsNullOrEmpty(paginationStateJson))
            {
                LoadPaginationState();
                if (advanceFilter.Count != 0)
                {
                    fundReturnAdvanceFilter();
                }
                else
                {
                    fuelStockNumberofPages = await GetfuelStockNumberofPages("");
                    await LoadData("");
                }
            }
            else
            {
                fuelStockPageActive = 1;
                fuelStockNumberofPages = await GetfuelStockNumberofPages("");
                await LoadData("");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/ProjectDashboardV2")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/ProjectDashboardV2")).moduleId);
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
            FileResult.Clear();
            QueryModel<ProjectPagingFilter> data = new QueryModel<ProjectPagingFilter>();
            data.Data = new ProjectPagingFilter();
            data.Data.PageNumber = fuelStockPageActive;
            data.Data.Filter = FilterData;
            data.Data.Username = "3";


            var resultdata = await ProjectPlanningServices.GetProjectHeader3(data);
            if (resultdata.Data != null)
            {
                FileResult = resultdata.Data;
            }
            StateHasChanged();
        }

        private async Task LoadMaster()
        {
            MasterTask.Clear();
            MasterProject.Clear();
            MasterSite.Clear();
            DetailTask.Clear();
            selectedId = 1;
            idProject = 1;
            idSite = 1;
            City = string.Empty;
            projectStart = DateTime.Now;
            projectEnd = DateTime.Now;
            Description = string.Empty;

            var dataMaster = await ProjectPlanningServices.GetMasterTask();
            if (dataMaster.Data != null)
            {
                foreach (var item in dataMaster.Data)
                {
                    MasterTask.Add(item);
                }
            }

            var dataMasterProject = await ProjectPlanningServices.GetMasterProject();
            if (dataMasterProject.Data != null)
            {
                foreach (var item in dataMasterProject.Data)
                {
                    MasterProject.Add(item);
                }
            }

            var dataMasterSite = await ProjectPlanningServices.GetMasterSite();
            if (dataMasterSite.Data != null)
            {
                foreach (var item in dataMasterSite.Data)
                {
                    MasterSite.Add(item);
                }

                idSite = MasterSite.FirstOrDefault().IdSite;
            }


            StateHasChanged();
        }

        private async Task GetDetail(string id)
        {
            SavePaginationState();
            foreach (string data in userPriv)
            {
                Priv = Priv + "|" + data;
            }
            Priv = Encrypt(Priv);
            navigate.NavigateTo($"/ProjectTask/{id}/{Priv}");
        }

        static string Encrypt(string plainText)
        {
            byte[] plainBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainBytes);
        }

        private void CompletedRejectAsync(int id, int flagData)
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;
            IdDetailFlag = id;
            FlagData = flagData;
            if (flagData == 2)
            {
                Remark = string.Empty;
                alertMessageRemark = string.Empty;
                remarkReject = false;
                boolReject = true;
            }
            else
            {
                boolReject = false;
            }
            StateHasChanged();
        }

        private async Task CompleteDataTask(int IdTask)
        {
            isLoading = true;
            try
            {
                QueryModel<ProjectHeader> dataDetail = new QueryModel<ProjectHeader>();
                dataDetail.Data = new ProjectHeader();

                dataDetail.Data.Id = IdTask;
                dataDetail.Data.IdStatus = 3;
                dataDetail.userEmail = loginService.activeUser.userName;
                var result = await ProjectPlanningServices.UpdateProjectHeaderStatus(dataDetail);
                if (result.isSuccess == true)
                {

                    IdDetailFlag = 0;
                }
                else
                {
                    alertMessage = result.ErrorMessage;
                    IdDetailFlag = 0;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task RejectDataTask(int IdTask, string Remark)
        {
            isLoading = true;
            try
            {
                QueryModel<ProjectHeader> dataDetail = new QueryModel<ProjectHeader>();
                dataDetail.Data = new ProjectHeader();

                dataDetail.Data.Id = IdTask;
                dataDetail.Data.IdStatus = 5;
                dataDetail.Data.RejectNote = Remark;
                dataDetail.userEmail = loginService.activeUser.userName;
                var result = await ProjectPlanningServices.UpdateProjectHeaderStatus(dataDetail);
                if (result.isSuccess == true)
                {

                    IdDetailFlag = 0;
                }
                else
                {
                    alertMessage = result.ErrorMessage;
                    IdDetailFlag = 0;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice, string remark)
        {
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == true && FlagData == 1)
            {
                await CompleteDataTask(IdDetailFlag);
                await LoadData("");

                isModalVisible = false;
                isConfirmButtonClicked = false;
            }
            else if (userChoice == true && isConfirmButtonClicked == true && FlagData == 2 && remark.Replace(" ", "") != "")
            {
                await RejectDataTask(IdDetailFlag, remark);
                await LoadData("");

                isModalVisible = false;
                isConfirmButtonClicked = false;
            }
            else if (userChoice == true && isConfirmButtonClicked == true && FlagData == 2 && remark.Replace(" ", "") == "")
            {
                isModalVisible = true;
                remarkReject = true;
                alertMessageRemark = "Remark Mandatory..!!";
            }
            else
            {
                IdDetailFlag = 0;
                isModalVisible = false;
                isConfirmButtonClicked = false;
            }


            StateHasChanged();

        }

        private void addLine()
        {
            ProjectTask newData = new ProjectTask();
            var selectedOption = MasterTask.FirstOrDefault(proc => proc.IdTask == selectedId);
            if (selectedOption != null)
            {
                newData.IdMasterTask = selectedOption.IdTask;
                newData.TaskName = selectedOption.TaskName;
                newData.TaskStart = DateTime.Now;
                newData.TaskEnd = DateTime.Now;
                newData.MaxDateUpload = DateTime.Now;

                DetailTask.Add(

                    newData

                );
            }
        }

        private void deleteTask(ProjectTask data)
        {
            DetailTask.Remove(data);
        }

        private void AddProjectAsync()
        {
            isConfirmButtonClicked2 = true;
            isModalVisible2 = true;
            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync2(bool choice)
        {
            userChoice2 = choice;

            if (userChoice2 == true && isConfirmButtonClicked2 == true)
            {
                await CreteProject();
                await LoadData("");
            }

            isModalVisible2 = false;
            isConfirmButtonClicked2 = false;
            StateHasChanged();

        }

        private async Task CreteProject()
        {
            try
            {
                QueryModel<ProjectData> dataDetail = new QueryModel<ProjectData>();
                dataDetail.Data = new ProjectData();

                string GetSite = MasterSite.Where(id => id.IdSite == idSite).FirstOrDefault().SiteName;

                dataDetail.Data.ProjectHeader.IdMasterProject = idProject;
                dataDetail.Data.ProjectHeader.IdSite = idSite;
                dataDetail.Data.ProjectHeader.SiteName = GetSite;
                dataDetail.Data.ProjectHeader.City = City;
                dataDetail.Data.ProjectHeader.ProjectStart = projectStart;
                dataDetail.Data.ProjectHeader.ProjectEnd = projectEnd;
                dataDetail.Data.ProjectHeader.Description = Description;

                foreach (var detail in DetailTask)
                {
                    detail.IdProjectHeader = idProject;
                }
                dataDetail.Data.ProjectTask = DetailTask;
                dataDetail.Data.ProjectHeader.CreatedBy = loginService.activeUser.userName;
                dataDetail.userEmail = loginService.activeUser.userName;
                var result = await ProjectPlanningServices.InsertProject(dataDetail);
                if (result.isSuccess == true)
                {

                    await _jsModule.InvokeVoidAsync("closePreviewModal");
                }
                else
                {
                    alertMessage = result.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }

            StateHasChanged();
        }

        private async Task<int?> GetfuelStockNumberofPages(string FilterData)
        {
            int? val = 0;
            try
            {
                QueryModel<ProjectPagingFilter> data = new QueryModel<ProjectPagingFilter>();
                data.Data = new ProjectPagingFilter();
                data.Data.Filter = FilterData;
                data.Data.Username = "3";

                var restRow = await ProjectPlanningServices.GetProjectHeader3TotalRow(data);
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
                        compileCond += $"ppph.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("City"))
                    {
                        compileCond += $"ppph.City LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("IdCode"))
                    {
                        compileCond += $"ppph.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Status"))
                    {
                        compileCond += $"ppms.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("CreatedBy"))
                    {
                        compileCond += $"ppph.CreatedBy LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Description"))
                    {
                        compileCond += $"ppph.Description LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
                        if (fil.type.Equals("SiteName"))
                        {
                            compileCond += $"ppph.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("City"))
                        {
                            compileCond += $"ppph.City LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("IdCode"))
                        {
                            compileCond += $"ppph.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Status"))
                        {
                            compileCond += $"ppms.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("CreatedBy"))
                        {
                            compileCond += $"ppph.CreatedBy LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Description"))
                        {
                            compileCond += $"ppph.Description LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(compileCond);

                    fuelStockNumberofPages = await GetfuelStockNumberofPages(compileCond);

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
                //isLoading = false;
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
                ProjectLastPage paginationState = new();

                paginationState.fuelStockPageActive = fuelStockPageActive;
                paginationState.fundReturnPageActive = fundReturnPageActive;
                paginationState.isAdvancedFilterActive = isAdvancedFilterActive;
                paginationState.advanceFilter = advanceFilter;
                paginationState.advanceFilterOperandi = advanceFilterOperandi;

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
                    var paginationState = System.Text.Json.JsonSerializer.Deserialize<ProjectLastPage>(paginationStateJson);

                    fuelStockPageActive = paginationState.fuelStockPageActive;
                    fundReturnPageActive = paginationState.fundReturnPageActive;
                    isAdvancedFilterActive = paginationState.isAdvancedFilterActive;
                    advanceFilter = paginationState.advanceFilter;
                    advanceFilterOperandi = paginationState.advanceFilterOperandi;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
    }
}

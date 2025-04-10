using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Services.ProjectPlanningServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.ProjectPlanning;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using AntDesign;

namespace SupplyChainApplication.Client.Pages.ProjectPlanning
{
    public partial class CreateProject : ComponentBase
    {
        private List<ProjectTask> DetailTask = new List<ProjectTask>();
        List<MasterTask> MasterTask = new List<MasterTask>();
        List<MasterProject> MasterProject = new List<MasterProject>();
        List<MasterSite> MasterSite = new List<MasterSite>();
        List<MasterUser> MasterUser = new List<MasterUser>();

        public string? alertMessage = string.Empty;
        private string selectedName = string.Empty;
        private int idProject = 1;
        private int idSite = 1;
        private string Sitename = string.Empty;
        private string City = string.Empty;
        private DateTime projectStart;
        private DateTime projectEnd;
        private string Description = string.Empty;
        private bool userChoice2;
        private bool isConfirmButtonClicked2 = false;
        private bool isModalVisible2 = false;
        private int TotalDaysHeader;
        private List<string> userPriv = new();
        private UserPrivileges privilegeDataParam = new();
        private bool isLoading = false;
        string userName = string.Empty;
        bool valTaskUser = true;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            await LoadMaster();
            isLoading = false;
        }

        private async Task OnProjectChanged(ChangeEventArgs e)
        {
            MasterTask.Clear();
            idProject = Convert.ToInt32(e.Value);

            var dataMaster = await ProjectPlanningServices.GetMasterTaskByProject(idProject.ToString());
            if (dataMaster.Data != null)
            {
                foreach (var item in dataMaster.Data)
                {
                    if (item.IdMasterProject == idProject)
                    {
                        MasterTask.Add(item);
                    }
                }
            }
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/CreateProject")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/CreateProject")).moduleId);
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

        private async Task LoadMaster()
        {
            MasterTask.Clear();
            MasterProject.Clear();
            MasterSite.Clear();
            DetailTask.Clear();
            //selectedId = 1;
            idProject = 1;
            idSite = 1;
            City = string.Empty;
            projectStart = DateTime.Now;
            projectEnd = DateTime.Now;
            Description = string.Empty;


            var dataMasterProject = await ProjectPlanningServices.GetMasterProject();
            if (dataMasterProject.Data != null)
            {
                foreach (var item in dataMasterProject.Data)
                {
                    MasterProject.Add(item);
                }
            }

            var dataMaster = await ProjectPlanningServices.GetMasterTaskByProject(idProject.ToString());
            if (dataMaster.Data != null)
            {
                foreach (var item in dataMaster.Data)
                {
                    if (item.IdMasterProject == idProject)
                    {
                        MasterTask.Add(item);
                    }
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

            var dataMasterUser = await ProjectPlanningServices.GetMasterUser();
            if (dataMasterUser.Data != null)
            {
                foreach (var item in dataMasterUser.Data)
                {
                    MasterUser.Add(item);
                }

            }

            StateHasChanged();
        }

        private void addLine()
        {
            ProjectTask newData = new ProjectTask();
            var selectedOption = MasterTask.FirstOrDefault(proc => proc.TaskName == selectedName);
            if (selectedOption != null)
            {
                if (DetailTask.Count != 0)
                {
                    var maxId = DetailTask.Max(obj => obj.Id);

                    newData.Id = maxId + 1;
                    newData.IdMasterTask = selectedOption.IdTask;
                    newData.TaskName = selectedOption.TaskName;
                    newData.TaskStart = projectStart;
                    newData.TaskEnd = projectStart;
                    newData.MaxDateUpload = DateTime.Now;
                }
                else
                {
                    newData.Id = 1;
                    newData.IdMasterTask = selectedOption.IdTask;
                    newData.TaskName = selectedOption.TaskName;
                    newData.TaskStart = projectStart;
                    newData.TaskEnd = projectStart;
                    newData.MaxDateUpload = DateTime.Now;
                }


                DetailTask.Add(
                    newData
                );
                DetailTask = DetailTask.OrderByDescending(task => task.Id).ToList();
                selectedName = string.Empty;
            }
        }

        private void deleteTask(ProjectTask data)
        {
            DetailTask.Remove(data);
        }

        private void AddProjectAsync()
        {

            foreach (var task in DetailTask)
            {
                if (!MasterUser.Any(data => data.Username == task.TaskAssignUser))
                {
                    valTaskUser = false;
                    break;
                }
                else
                {
                    valTaskUser = true;
                }

            }

            if (valTaskUser == true)
            {
                isConfirmButtonClicked2 = true;
                isModalVisible2 = true;
            }


            StateHasChanged();
        }

        private async Task CreteProject()
        {
            isLoading = true;
            try
            {
                QueryModel<ProjectData> dataDetail = new QueryModel<ProjectData>();
                dataDetail.Data = new ProjectData();

                string GetSite = MasterSite.Where(id => id.IdSite == idSite).FirstOrDefault().SiteName;
                DetailTask = DetailTask.OrderBy(data => data.Id).ToList();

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
                    if (dataDetail.Data.ProjectHeader.IdMasterProject == 1)
                    {
                        navigate.NavigateTo($"/ProjectDashboard");
                    }
                    else
                    {
                        navigate.NavigateTo($"/ProjectDashboardV2");
                    }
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
            isLoading = false;
            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync2(bool choice)
        {
            userChoice2 = choice;

            if (userChoice2 == true && isConfirmButtonClicked2 == true)
            {
                await CreteProject();
            }

            isModalVisible2 = false;
            isConfirmButtonClicked2 = false;
            StateHasChanged();

        }

        private void OnInputBlur(FocusEventArgs e)
        {
            projectEnd = projectStart.AddDays(TotalDaysHeader);
            StateHasChanged();
        }

        private void OnTotalDaysChanged(ProjectTask task)
        {
            task.TaskEnd = task.TaskStart.AddDays(task.TotalDays);
            StateHasChanged();
        }


    }
}

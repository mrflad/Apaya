using AntDesign;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.ProjectPlanning;
using System.ComponentModel;
using System.Data;
using System.Globalization;


namespace SupplyChainApplication.Client.Pages.ProjectPlanning
{
    public partial class ProjectTaskPages : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        [Parameter]
        public string DataPriv { get; set; }

        public string? alertMessage;
        public ProjectData FileResult = new ProjectData();
        public ProjectDataDetail StatusResult = new ProjectDataDetail();
        private bool isModalVisible = false;
        private bool isEdit = false;
        private bool isAddTask = false;
        private ProjectHeader modelEditHeader = new ProjectHeader();
        private bool userChoice;
        private bool userChoice2;
        private bool userChoice3;
        private bool isConfirmButtonClicked = false;
        private bool isConfirmButtonClicked2 = false;
        private bool isConfirmButtonClicked3 = false;
        int IdReject;
        int IdDetailFlag;
        int FlagData;
        string IdHeader = string.Empty;
        string IdTask = string.Empty;
        private bool isModalVisible2 = false;
        private bool isModalVisible3 = false;
        List<ProjectDetailFile> DataFile = new List<ProjectDetailFile>();
        private ElementReference CloseModal;
        int totalweek = 0;
        private int idSite = 1;
        List<MasterTask> MasterTask = new List<MasterTask>();
        List<ProjectTask> ProjectTaskAdd = new List<ProjectTask>();
        ProjectTask SingleProjectTaskAdd = new ProjectTask();
        List<MasterUser> MasterUser = new List<MasterUser>();
        private string selectedName = string.Empty;
        private int idProject = 1;

        int IdProject = 0;
        int TaskId = 0;
        string TaskName = string.Empty;
        DateTime detailDate = DateTime.Now;
        string Description = string.Empty;

        private IJSObjectReference _jsModule;

        public int TotalMonth = 0;
        public string TotalWeekData = string.Empty;
        public List<Dictionary<int, int>> MonthData = new List<Dictionary<int, int>>();
        public List<NewData> ValData = new List<NewData>();
        List<MasterSite> MasterSite = new List<MasterSite>();
        List<MasterProject> MasterProject = new List<MasterProject>();
        int LastValStart;
        int LastValEnd;
        int LastYear;
        int LastTotalMonth;
        private Guid inputFileId = Guid.NewGuid();
        public string alertMessageUpload = string.Empty;
        

        Dictionary<int, Dictionary<int, int>> monthsPerYear = new Dictionary<int, Dictionary<int, int>>();

        int FirstYear = 0;
        int LastWeekEnd = 0;
        bool boolReject = false;
        string Remark = string.Empty;
        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        private bool isLoading = false;
        private List<string> userPriv = new();
        //private UserPrivileges privilegeDataParam = new();


        DataTes[] dataTes;

        public class DataTes
        {
            public string taskname { get; set; } = string.Empty;

            public string taskstart { get; set; } = string.Empty;
            public string taskend { get; set; } = string.Empty;
            public string MaxDateUpload { get; set; } = string.Empty;

            public int EndWeekTask { get; set; } = 0;
            public int StartWeekTask { get; set; } = 0;

            public int ActualStartWeek { get; set; } = 0;
            public int ActualEndWeek { get; set; } = 0;
            public int status { get; set; } = 0;
            public string namestatus { get; set; } = string.Empty;

            public int taotalweekval { get; set; } = 0;
            public int ActualWeek { get; set; } = 0;
            public int StartWeekActual { get; set; } = 0;

            public int Idstatus { get; set; } = 0;

        }

        public class NewData
        {
            public ProjectTask? ProjectTask { get; set; }
            public int ValEstimation { get; set; } = 0;
            public int ValActual { get; set; } = 0;

            public int ValTmp { get; set; } = 0;

        }


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            AddPriv(Decrypt(DataPriv));
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ProjectPlanning/ProjectTaskPages.razor.js");
            await LoadData();
            isLoading = false;

        }


        private async Task caclData()
        {
            List<DataTes> dataList = new List<DataTes>();
            string tasknameData = string.Empty;
            string taskstartData = string.Empty;
            string taskendData = string.Empty;
            string MaxDateUploadData = string.Empty;
            int EndWeekTaskData = 0;
            int StartWeekTaskData = 0;
            int ActualStartWeekData = 0;
            int ActualEndWeekWeekData = 0;
            int statusdata = 0;
            string statusnamedata = string.Empty;
            int valtotalweeksData = 0;
            int totalweekdata = 0;

            int ActualWeekdata = 0;
            int StartWeekActualdata = 0;
            int idstatusdata = 0;

            try
            {
                foreach (var data in ValData)
                {
                    totalweekdata = 0;
                    CalendarWeekRule rule = CalendarWeekRule.FirstDay;
                    DayOfWeek firstDayOfWeek = DayOfWeek.Sunday;
                    int StartWeekTask = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(data.ProjectTask.TaskStart, rule, firstDayOfWeek);
                    int EndWeekTask = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(data.ProjectTask.TaskEnd, rule, firstDayOfWeek);

                    tasknameData = data.ProjectTask.TaskName;
                    taskstartData = data.ProjectTask.TaskStart.ToString("dd-MM-yyyy");
                    taskendData = data.ProjectTask.TaskEnd.ToString("dd-MM-yyyy");

                    if (StartWeekTask == 1 && data.ProjectTask.TaskStart.Year == FirstYear)
                    {
                        StartWeekTaskData = StartWeekTask - 1;
                        EndWeekTaskData = EndWeekTask;
                    }
                    else
                    {
                        if (FirstYear < data.ProjectTask.TaskStart.Year)
                        {
                            int valDiffYear = data.ProjectTask.TaskStart.Year - FirstYear;
                            int valTotalYear = GetWeeksInYear(data.ProjectTask.TaskStart.Year, rule, firstDayOfWeek) * valDiffYear;
                            StartWeekTask = valTotalYear + StartWeekTask;
                        }

                        if (FirstYear < data.ProjectTask.TaskEnd.Year)
                        {
                            int valDiffYear = data.ProjectTask.TaskEnd.Year - FirstYear;
                            int valTotalYear = GetWeeksInYear(data.ProjectTask.TaskStart.Year, rule, firstDayOfWeek) * valDiffYear;
                            EndWeekTask = valTotalYear + EndWeekTask;
                        }


                        StartWeekTask = StartWeekTask - 1;
                        EndWeekTask = EndWeekTask - StartWeekTask;

                        StartWeekTaskData = StartWeekTask;
                        EndWeekTaskData = EndWeekTask;

                    }


                    if (data.ProjectTask.MaxDateUpload != DateTime.MinValue)
                    {
                        if (data.ProjectTask.MaxDateUpload > data.ProjectTask.TaskEnd)
                        {
                            statusdata = 2;
                        }
                        else
                        {
                            if (data.ProjectTask.MaxDateUpload < data.ProjectTask.TaskStart)
                            {
                                statusdata = 3;
                            }
                            else
                            {
                                statusdata = 4;
                            }
                        }
                    }
                    else
                    {
                        statusdata = 1;
                    }

                    statusnamedata = data.ProjectTask.StatusName;
                    idstatusdata = data.ProjectTask.IdStatus;


                    foreach (var entryYear in monthsPerYear)
                    {
                        foreach (var entryMonth in entryYear.Value)
                        {
                            int numberOfWeeks = entryMonth.Value;
                            for (int dataval = 1; dataval <= numberOfWeeks; dataval++)
                            {
                                totalweekdata = totalweekdata + 1;
                            }
                        }
                    }



                    int StartWeekActual = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(data.ProjectTask.TaskStart, rule, firstDayOfWeek);
                    int EndWeekActual = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(data.ProjectTask.TaskEnd, rule, firstDayOfWeek);
                    int ActualWeek = 0;
                    int ActualStartWeek = 0;
                    int ActualEndWeekWeek = 0;



                    if (FirstYear < data.ProjectTask.TaskStart.Year)
                    {
                        int valDiffYear = data.ProjectTask.TaskStart.Year - FirstYear;
                        int valTotalYear = GetWeeksInYear(data.ProjectTask.TaskStart.Year, rule, firstDayOfWeek) * valDiffYear;
                        StartWeekActual = valTotalYear + StartWeekActual;
                    }


                    if (FirstYear < data.ProjectTask.TaskEnd.Year)
                    {
                        int valDiffYear = data.ProjectTask.TaskEnd.Year - FirstYear;
                        int valTotalYear = GetWeeksInYear(data.ProjectTask.TaskStart.Year, rule, firstDayOfWeek) * valDiffYear;
                        EndWeekActual = valTotalYear + EndWeekActual;
                    }


                    if (data.ProjectTask.MaxDateUpload != DateTime.MinValue)
                    {

                        if (FirstYear == data.ProjectTask.MaxDateUpload.Year)
                        {
                            ActualWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(data.ProjectTask.MaxDateUpload, rule, firstDayOfWeek);
                        }
                        else if (FirstYear < data.ProjectTask.MaxDateUpload.Year)
                        {
                            ActualWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(data.ProjectTask.MaxDateUpload, rule, firstDayOfWeek) - 1;
                        }
                        else
                        {
                            ActualWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(data.ProjectTask.MaxDateUpload, rule, firstDayOfWeek) + 1;
                        }

                        if (data.ProjectTask.MaxDateUpload.Year >= data.ProjectTask.TaskEnd.Year)
                        {
                            int valDiffYear = data.ProjectTask.MaxDateUpload.Year - FirstYear;
                            int valTotalYear = GetWeeksInYear(data.ProjectTask.TaskStart.Year, rule, firstDayOfWeek) * valDiffYear;
                            ActualWeek = valTotalYear + ActualWeek;
                        }

                    }


                    if (ActualWeek < StartWeekActual)
                    {
                        ActualStartWeek = ActualWeek - 1;
                    }
                    else
                    {
                        ActualStartWeek = StartWeekActual - 1;
                    }

                    if (ActualWeek < StartWeekActual)
                    {
                        ActualEndWeekWeek = StartWeekActual - ActualStartWeek;
                    }
                    else
                    {
                        ActualEndWeekWeek = ActualWeek - ActualStartWeek;
                    }

                    if (ActualWeek != 0)
                    {
                        if (StartWeekActual >= 2)
                        {
                            if (ActualStartWeek >= 1)
                            {
                                ActualStartWeekData = ActualStartWeek;
                            }
                        }

                        if (ActualEndWeekWeek > EndWeekTask)
                        {
                            ActualEndWeekWeekData = ActualEndWeekWeek;

                        }
                        else
                        {
                            ActualEndWeekWeekData = ActualEndWeekWeek;
                        }
                    }
                    else
                    {
                        //< TableCell ></ TableCell >
                    }

                    ActualWeekdata = ActualWeek;
                    StartWeekActualdata = StartWeekActual;
                    MaxDateUploadData = data.ProjectTask.MaxDateUpload.ToString("dd-MM-yyyy");

                    DataTes dataVal = new DataTes
                    {
                        taskname = tasknameData,
                        taskstart = taskstartData,
                        taskend = taskendData,
                        EndWeekTask = EndWeekTaskData,
                        StartWeekTask = StartWeekTaskData,
                        ActualStartWeek = ActualStartWeekData,
                        ActualEndWeek = ActualEndWeekWeekData,
                        status = statusdata,
                        namestatus = statusnamedata,
                        taotalweekval = totalweekdata,
                        ActualWeek = ActualWeekdata,
                        StartWeekActual = StartWeekActualdata,
                        MaxDateUpload = MaxDateUploadData,
                        Idstatus = idstatusdata,
                    };

                    dataList.Add(dataVal);

                }

                dataTes = dataList.ToArray();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }


        }

        private async Task LoadData()
        {
            FileResult = new ProjectData();
            SingleProjectTaskAdd = new ProjectTask();
            ProjectTaskAdd.Clear();
            modelEditHeader = new ProjectHeader();
            MasterTask.Clear();
            var data = await ProjectPlanningServices.GetProjectTask(Id);
            if (data.Data != null)
            {
                FileResult = data.Data;
                modelEditHeader = FileResult.ProjectHeader;
            }

            var dataMasterUser = await ProjectPlanningServices.GetMasterUser();
            if (dataMasterUser.Data != null)
            {
                foreach (var item in dataMasterUser.Data)
                {
                    MasterUser.Add(item);
                }

            }

            var idProject = data.Data.ProjectHeader.IdMasterProject;
            IdProject = data.Data.ProjectHeader.Id;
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

            var dataMasterProject = await ProjectPlanningServices.GetMasterProject();
            if (dataMasterProject.Data != null)
            {
                foreach (var item in dataMasterProject.Data)
                {
                    MasterProject.Add(item);
                }
            }
            StateHasChanged();
        }

        

        private async Task editHeader()
        {
            isEdit = !isEdit;
            StateHasChanged();
        }
        private async Task saveHeader()
        {
            isLoading = true;
            isEdit = !isEdit;
            QueryModel<ProjectHeader> UpHeader = new QueryModel<ProjectHeader>();
            UpHeader.Data = new ProjectHeader();
            UpHeader.Data = modelEditHeader;
            UpHeader.Data.Id = Convert.ToInt32(Id);
            
            var sd = await ProjectPlanningServices.UpdateHeader(UpHeader);
            if (sd.isSuccess)
            {
                await OnInitializedAsync();
            }
            else
            {
                alertMessage = sd.ErrorMessage.ToString();
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task popupAddTask()
        {
            isAddTask = !isAddTask;
            ProjectTaskAdd.Clear();
            SingleProjectTaskAdd = new ProjectTask();
            SingleProjectTaskAdd.TaskStart = DateTime.Now;
            SingleProjectTaskAdd.TaskEnd = DateTime.Now;
            //ProjectTaskAdd.Add(new ProjectTask());
            StateHasChanged();
        }

        private async Task SaveTask()
        {
            isLoading = true;
            isAddTask = false;
            ProjectTaskAdd.Clear();
            SingleProjectTaskAdd.IdProjectHeader = Convert.ToInt32(Id);
            SingleProjectTaskAdd.IdStatus = 1;
            SingleProjectTaskAdd.TaskName = selectedName;
            SingleProjectTaskAdd.IdMasterTask = MasterTask.FirstOrDefault(x => x.TaskName == selectedName).IdTask;
            SingleProjectTaskAdd.MaxDateUpload = DateTime.Now;
            ProjectTaskAdd.Add(SingleProjectTaskAdd);
            QueryModel<List<ProjectTask>> dataTask = new QueryModel<List<ProjectTask>>();
            dataTask.Data = new List<ProjectTask>();
            dataTask.Data = ProjectTaskAdd.ToList();
            dataTask.userEmail = loginService.activeUser.userName;
            var result = await ProjectPlanningServices.AddTask(dataTask);
            await OnInitializedAsync();
            SingleProjectTaskAdd = null;
            ProjectTaskAdd.Clear();
            isLoading = false;
            StateHasChanged();
        }

        private async Task GetDataDetail(string IdProjectHeader, string IdProjectTask)
        {
            isLoading = true;
            try
            {
                await Clear();
                StatusResult = new ProjectDataDetail();
                IdHeader = IdProjectHeader;
                IdTask = IdProjectTask;
                var data = await ProjectPlanningServices.GetProjectDetail(IdProjectHeader, IdProjectTask);
                if (data.Data != null)
                {
                    StatusResult = data.Data;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task GetDataSummary()
        {
            isLoading = true;
            try
            {
                await Task.Delay(1000);
                await Clear();
                totalweek = 0;
                LastYear = 0;
                LastTotalMonth = 0;
                MonthData.Clear();
                ValData.Clear();
                FirstYear = FileResult.ProjectTask.Min(date => date.TaskStart).Year;
                await GetDataMonth();
                await GetTotalWeeksByMonth();
                await caclData();
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }

        private async void DownloadFile(string IdFile)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                var data = await ProjectPlanningServices.GetProjectDetailFile(IdFile);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data.fileContent);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", data.Data.fileName, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task RejectDetailAsync(int id)
        {
            isLoading = true;
            //isConfirmButtonClicked = true;
            //isModalVisible = true;
            IdReject = id;

            await RejectDataDetail(IdReject);
            await GetDataDetail(IdHeader, IdTask);
            await LoadData();
            isLoading = false;
            StateHasChanged();
        }

        private async Task CompletedRejectAsync(int id, int flagData)
        {
            isLoading = true;
            try
            {
                await Clear();
                isConfirmButtonClicked2 = true;
                isModalVisible2 = true;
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

            }
            catch (Exception ex)
            {
                alertMessageRemark = ex.Message;
            }
            isLoading = false;

            StateHasChanged();
        }

        private async Task RejectDataDetail(int IdDetail)
        {
            isLoading = true;
            try
            {
                SupplyChainApplication.Shared.DbModel.QueryModel<ProjectDetail2> dataDetail = new SupplyChainApplication.Shared.DbModel.QueryModel<ProjectDetail2>();
                dataDetail.Data = new ProjectDetail2();

                dataDetail.Data.Id = IdDetail;
                dataDetail.Data.IdStatus = 5;
                dataDetail.userEmail = loginService.activeUser.userName;
                var result = await ProjectPlanningServices.UpdateProjectDetailStatus(dataDetail);
                if (result.isSuccess == true)
                {
                    IdReject = 0;
                }
                else
                {
                    alertMessage = result.ErrorMessage;
                    IdReject = 0;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task CompleteDataTask(int IdTask)
        {
            isLoading = true;
            try
            {
                SupplyChainApplication.Shared.DbModel.QueryModel<ProjectTask> dataDetail = new SupplyChainApplication.Shared.DbModel.QueryModel<ProjectTask>();
                dataDetail.Data = new ProjectTask();

                dataDetail.Data.Id = IdTask;
                dataDetail.Data.IdStatus = 3;
                dataDetail.userEmail = loginService.activeUser.userName;
                var result = await ProjectPlanningServices.UpdateProjectTaskStatus(dataDetail);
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

        private async Task RejectDataTask(int IdTask, string remark)
        {
            isLoading = true;
            try
            {
                SupplyChainApplication.Shared.DbModel.QueryModel<ProjectTask> dataDetail = new SupplyChainApplication.Shared.DbModel.QueryModel<ProjectTask>();
                dataDetail.Data = new ProjectTask();

                dataDetail.Data.Id = IdTask;
                dataDetail.Data.IdStatus = 5;
                dataDetail.Data.RejectNote = remark;
                dataDetail.userEmail = loginService.activeUser.userName;
                var result = await ProjectPlanningServices.UpdateProjectTaskStatus(dataDetail);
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

        private async Task UploadDataDetail(int IdTask)
        {
            isLoading = true;
            try
            {
                SupplyChainApplication.Shared.DbModel.QueryModel<ProjectDetail> dataDetail = new SupplyChainApplication.Shared.DbModel.QueryModel<ProjectDetail>();
                dataDetail.Data = new ProjectDetail();

                dataDetail.Data.IdProjectTask = TaskId;
                dataDetail.Data.IdProjectHeader = IdProject;
                dataDetail.Data.DetailDate = detailDate;
                dataDetail.Data.Description = Description;
                dataDetail.Data.DetailFiles = DataFile;

                dataDetail.userEmail = loginService.activeUser.userName;
                var result = await ProjectPlanningServices.InsertProjectDetail(dataDetail);
                if (result.isSuccess == true)
                {
                    //await _jsModule.InvokeVoidAsync("closePreviewModal");
                    await LoadData();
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

        private async Task HandleUserChoiceAsync(bool choice)
        {
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == true)
            {
                await RejectDataDetail(IdReject);
                await GetDataDetail(IdHeader, IdTask);
                await LoadData();
            }
            else
            {
                IdReject = 0;
            }

            IdHeader = string.Empty;
            IdTask = string.Empty;

            isModalVisible = false;
            isConfirmButtonClicked = false;
            StateHasChanged();

        }

        private async Task HandleUserChoiceAsync2(bool choice, string remark)
        {
            userChoice2 = choice;

            if (userChoice2 == true && isConfirmButtonClicked2 == true && FlagData == 1)
            {
                await CompleteDataTask(IdDetailFlag);
                await LoadData();

                isModalVisible2 = false;
                isConfirmButtonClicked2 = false;
            }
            else if (userChoice2 == true && isConfirmButtonClicked2 == true && FlagData == 2 && remark.Replace(" ", "") != "")
            {
                await RejectDataTask(IdDetailFlag, remark);
                await LoadData();

                isModalVisible2 = false;
                isConfirmButtonClicked2 = false;
            }
            else if (userChoice2 == true && isConfirmButtonClicked2 == true && FlagData == 2 && remark.Replace(" ", "") == "")
            {
                isModalVisible2 = true;
                remarkReject = true;
                alertMessageRemark = "Remark Mandatory..!!";
            }
            else
            {
                IdDetailFlag = 0;
                isModalVisible2 = false;
                isConfirmButtonClicked2 = false;
            }

            StateHasChanged();

        }

        private async Task HandleUserChoiceAsync3(bool choice)
        {
            userChoice3 = choice;

            if (userChoice3 == true && isConfirmButtonClicked3 == true)
            {
                await UploadDataDetail(IdDetailFlag);

            }

            isModalVisible3 = false;
            isConfirmButtonClicked3 = false;
            StateHasChanged();

        }

        private async Task UploadDataAsync()
        {
            isLoading = true;
            await UploadDataDetail(IdDetailFlag);
            //isConfirmButtonClicked3 = true;
            //isModalVisible3 = true;
            await Clear();
            isLoading = false;
            StateHasChanged();
        }

        private async Task GetDataMonth()
        {
            try
            {
                foreach (var task in FileResult.ProjectTask)
                {
                    int yearStart = task.TaskStart.Year;
                    int yearEnd = task.TaskEnd.Year;

                    for (int year = yearStart; year <= yearEnd; year++)
                    {
                        int monthStart = 1;
                        int monthEnd = 12;

                        if (!monthsPerYear.ContainsKey(year))
                        {
                            monthsPerYear[year] = new Dictionary<int, int>();
                        }

                        for (int month = monthStart; month <= monthEnd; month++)
                        {

                            if (!monthsPerYear[year].ContainsKey(month))
                            {
                                DateTime firstDayOfMonth = new DateTime(year, month, 1);
                                int numberOfWeeks = GetIso8601WeeksInMonth(firstDayOfMonth);

                                monthsPerYear[year][month] = numberOfWeeks;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }


        }

        private static int GetIso8601WeeksInMonth(DateTime datedata)
        {

            int daysInMonth = DateTime.DaysInMonth(datedata.Year, datedata.Month);
            int daysOffset = (int)CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek - (int)datedata.DayOfWeek;
            int totalDays = daysInMonth + (daysOffset < 0 ? daysOffset : 0);
            return (totalDays / 7) + (totalDays % 7 > 0 ? 1 : 0);

        }

        private async Task GetTotalWeeksByMonth()
        {
            try
            {
                foreach (var data in FileResult.ProjectTask)
                {
                    NewData tmp1 = new NewData();
                    tmp1.ProjectTask = new ProjectTask();

                    tmp1.ProjectTask.MaxDateUpload = data.MaxDateUpload;
                    tmp1.ProjectTask.TaskName = data.TaskName;
                    tmp1.ProjectTask.TaskStart = data.TaskStart;
                    tmp1.ProjectTask.TaskEnd = data.TaskEnd;
                    tmp1.ProjectTask.StatusName = data.StatusName;
                    tmp1.ProjectTask.IdStatus = data.IdStatus;

                    ValData.Add(tmp1);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            try
            {
                DataFile.Clear();
                alertMessageUpload = string.Empty;
                long totalSize = 0;
                foreach (var file in e.GetMultipleFiles())
                {
                    if (file.Size <= 5242880)
                    {
                        ProjectDetailFile newData = new ProjectDetailFile();


                        var datafile = file.OpenReadStream(5242880);
                        var fileBytes = new byte[datafile.Length];
                        await datafile.ReadAsync(fileBytes, 0, (int)fileBytes.Length);

                        newData.fileContent = fileBytes;
                        newData.FileName = file.Name;
                        newData.FileSize = file.Size;
                        newData.FileType = file.ContentType;

                        DataFile.Add(newData);
                        totalSize += file.Size;
                    }
                    else
                    {
                        inputFileId = Guid.NewGuid();
                        DataFile.Clear();
                        alertMessageUpload = "The data file must not exceed 5 MB.";
                        break;
                    }
                }

                if (totalSize > 5242880)
                {
                    inputFileId = Guid.NewGuid();
                    DataFile.Clear();
                    alertMessageUpload = "The total size of all files must not exceed 5 MB.";
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }

            StateHasChanged();
        }

        private async Task Clear()
        {
            DataFile.Clear();
            inputFileId = Guid.NewGuid();
            Description = string.Empty;
            alertMessageUpload = string.Empty;
            detailDate = DateTime.Now;
            monthsPerYear.Clear();
            ValData.Clear();
            dataTes = new DataTes[] { };
            StateHasChanged();
        }

        private async Task GetImportTaskData(int idTask)
        {
            await Clear();
            var task = FileResult.ProjectTask.Where(data => data.Id == idTask).FirstOrDefault();

            TaskName = task.TaskName;
            TaskId = task.Id;
            IdProject = task.IdProjectHeader;

            StateHasChanged();
        }

        public static int GetWeeksInYear(int year, CalendarWeekRule rule, DayOfWeek firstDayOfWeek)
        {
            DateTimeFormatInfo dfi = DateTimeFormatInfo.CurrentInfo;
            DateTime date = new DateTime(year, 12, 31);
            int week = dfi.Calendar.GetWeekOfYear(date, rule, firstDayOfWeek);
            return week;
        }

        private async Task GoBack()
        {
            await Clear();
            await JSRuntime.InvokeVoidAsync("history.go", -1);
        }

        private void AddPriv(string Priv)
        {
            string[] data = Priv.Split("|");

            foreach (string val in data)
            {
                if (val != "")
                {
                    userPriv.Add(val);
                }
            }
        }

        static string Decrypt(string cipherText)
        {
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            return System.Text.Encoding.UTF8.GetString(cipherBytes);
        }

    }
}

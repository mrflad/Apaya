using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SCBR.Models;
using SCBR.Models.DbModel;
using SCBR.Models.ProjectPlanning;
using SCBR.Models.Stream;
using SCBR.Services;
using System.Data;
using System.Net.Http.Json;

namespace SCBR.Controllers
{

    [Route("api/ProjectPlanningBR")]
    [ApiController]
    public class ProjectPlanningController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private string SupplierSignature;
        private string UserSignature;

        ProjectPlanningService ProjectPlanningService = new ProjectPlanningService();


        public ProjectPlanningController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PathFolder = config.GetValue<string>("File:ProjecPlanning:UploadFilePath");
        }

        [HttpGet("GetMasterProject")]
        public async Task<IActionResult> GetMasterProject()
        {
            ResultModel<List<MasterProject>> res = new ResultModel<List<MasterProject>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterProject>>>($"api/ProjectPlanningDA/GetMasterProject");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetMasterUser")]
        public async Task<IActionResult> GetMasterUser()
        {
            ResultModel<List<MasterUser>> res = new ResultModel<List<MasterUser>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterUser>>>($"api/ProjectPlanningDA/GetMasterUser");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetMasterTask")]
        public async Task<IActionResult> GetMasterTask()
        {
            ResultModel<List<MasterTask>> res = new ResultModel<List<MasterTask>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterTask>>>($"api/ProjectPlanningDA/GetMasterTask");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpGet("GetMasterTaskByProject/{ProjectId}")]
        public async Task<IActionResult> GetMasterTaskByProject(string ProjectId)
        {
            ResultModel<List<MasterTask>> res = new ResultModel<List<MasterTask>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterTask>>>($"api/ProjectPlanningDA/GetMasterTaskByProject/{ProjectId}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetMasterSite")]
        public async Task<IActionResult> GetMasterSite()
        {
            ResultModel<List<MasterSite>> res = new ResultModel<List<MasterSite>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterSite>>>($"api/ProjectPlanningDA/GetMasterSite");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetProjectHeader/{Username}")]
        public async Task<IActionResult> GetProjectHeader(string Username)
        {
            ResultModel<List<ProjectHeader>> res = new ResultModel<List<ProjectHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ProjectHeader>>>($"api/ProjectPlanningDA/GetProjectHeader/{Username}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetProjectHeader2")]
        public async Task<IActionResult> GetProjectHeader2(QueryModel<ProjectPagingFilter> data)
        {
            ResultModel<List<ProjectHeader>> res = new ResultModel<List<ProjectHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanningDA/GetProjectHeader2", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ProjectHeader>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetProjectHeader2TotalRow")]
        public async Task<IActionResult> GetProjectHeader2TotalRow(QueryModel<ProjectPagingFilter> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanningDA/GetProjectHeader2TotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetProjectHeader3")]
        public async Task<IActionResult> GetProjectHeader3(QueryModel<ProjectPagingFilter> data)
        {
            ResultModel<List<ProjectHeader>> res = new ResultModel<List<ProjectHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanningDA/GetProjectHeader3", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ProjectHeader>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetProjectHeader3TotalRow")]
        public async Task<IActionResult> GetProjectHeader3TotalRow(QueryModel<ProjectPagingFilter> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanningDA/GetProjectHeader3TotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpGet("GetProjectTask/{IdProjectHeader}")]
        public async Task<IActionResult> GetProjectTask(string IdProjectHeader)
        {
            ResultModel<ProjectData> res = new ResultModel<ProjectData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ProjectData>>($"api/ProjectPlanningDA/GetProjectTask/{IdProjectHeader}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetProjectDetail/{IdProjectHeader}/{IdProjectTask}")]
        public async Task<IActionResult> GetProjectDetail(string IdProjectHeader, string IdProjectTask)
        {
            ResultModel<ProjectDataDetail> res = new ResultModel<ProjectDataDetail>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ProjectDataDetail>>($"api/ProjectPlanningDA/GetProjectDetail/{IdProjectHeader}/{IdProjectTask}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetProjectDetailFile/{IdFile}")]
        public async Task<IActionResult> GetProjectDetailFile(string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/ProjectPlanningDA/GetProjectDetailFile/{IdFile}");
                if (result.Data != null)
                {
                    byte[] DataStream = ProjectPlanningService.DownloadFile(PathFolder + result.Data.filePath);

                    result.Data.fileContent = DataStream;

                    if (result.isSuccess)
                    {
                        res.Data = result.Data;

                        res.isSuccess = result.isSuccess;
                        res.ErrorCode = result.ErrorCode;
                        res.ErrorMessage = result.ErrorMessage;

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = null;

                        res.isSuccess = result.isSuccess;
                        res.ErrorCode = result.ErrorCode;
                        res.ErrorMessage = result.ErrorMessage;

                        actionResult = Ok(res);
                    }
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateProjectHeaderStatus")]
        public async Task<IActionResult> UpdateProjectHeaderStatus(QueryModel<ProjectHeader> data)
        {
            ResultModel<QueryModel<ProjectHeader>> res = new ResultModel<QueryModel<ProjectHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectHeader>>($"api/ProjectPlanningDA/UpdateProjectHeaderStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectHeader>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateProjectTaskStatus")]
        public async Task<IActionResult> UpdateProjectTaskStatus(QueryModel<ProjectTask> data)
        {
            ResultModel<QueryModel<ProjectTask>> res = new ResultModel<QueryModel<ProjectTask>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectTask>>($"api/ProjectPlanningDA/UpdateProjectTaskStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectTask>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateProjectTaskData")]
        public async Task<IActionResult> UpdateProjectTaskData(QueryModel<ProjectTask> data)
        {
            ResultModel<QueryModel<ProjectTask>> res = new ResultModel<QueryModel<ProjectTask>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectTask>>($"api/ProjectPlanningDA/UpdateProjectTaskData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectTask>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateProjectDetailStatus")]
        public async Task<IActionResult> UpdateProjectDetailStatus(QueryModel<ProjectDetail2> data)
        {
            ResultModel<QueryModel<ProjectDetail2>> res = new ResultModel<QueryModel<ProjectDetail2>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectDetail2>>($"api/ProjectPlanningDA/UpdateProjectDetailStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectDetail2>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertProjectHeader")]
        public async Task<IActionResult> InsertProjectHeader(QueryModel<ProjectHeader> data)
        {
            ResultModel<QueryModel<ProjectHeader>> res = new ResultModel<QueryModel<ProjectHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectHeader>>($"api/ProjectPlanningDA/InsertProjectHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectHeader>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertProjectTask")]
        public async Task<IActionResult> InsertProjectTask(QueryModel<List<ProjectTask>> data)
        {
            ResultModel<QueryModel<List<ProjectTask>>> res = new ResultModel<QueryModel<List<ProjectTask>>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<List<ProjectTask>>>($"api/ProjectPlanningDA/InsertProjectTask", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<List<ProjectTask>>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertProjectDetail")]
        public async Task<IActionResult> InsertProjectDetail(QueryModel<ProjectDetail> data)
        {
            ResultModel<QueryModel<ProjectDetail>> res = new ResultModel<QueryModel<ProjectDetail>>();
            List<ProjectDetailFile> tmpData = new List<ProjectDetailFile>();
            IActionResult actionResult = null;

            try
            {
                var GetProject = await _http.GetFromJsonAsync<ResultModel<ProjectData>>($"api/ProjectPlanningDA/GetProjectTask/{data.Data.IdProjectHeader}");
                if (GetProject.Data != null)
                {
                    var GetTask = GetProject.Data.ProjectTask.Where(a => a.Id == data.Data.IdProjectTask).FirstOrDefault();
                    if (GetTask != null)
                    {
                        if (GetProject.Data.ProjectHeader.IdStatus != 3 && GetTask.IdStatus != 3)
                        {
                            foreach (ProjectDetailFile file in data.Data.DetailFiles)
                            {
                                file.FileName = Path.GetRandomFileName() + "_" + file.FileName;
                                file.FilePath = ProjectPlanningService.getDateFolder() + "\\" + file.FileName;
                                tmpData.Add(file);
                            }

                            data.Data.DetailFiles = tmpData;

                            var result = await _http.PostAsJsonAsync<QueryModel<ProjectDetail>>($"api/ProjectPlanningDA/InsertProjectDetail", data);
                            var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectDetail>>>();

                            res.Data = respBody.Data;
                            res.isSuccess = respBody.isSuccess;
                            res.ErrorCode = respBody.ErrorCode;
                            res.ErrorMessage = respBody.ErrorMessage;

                            foreach (ProjectDetailFile file in data.Data.DetailFiles)
                            {
                                ProjectPlanningService.SaveFile(PathFolder, file.fileContent, file.FileName);
                            }

                            actionResult = Ok(res);
                        }
                        else
                        {
                            res.Data = null;
                            res.isSuccess = true;
                            res.ErrorCode = "01";
                            res.ErrorMessage = "Project or Task Already Completed..!";

                            actionResult = Ok(res);
                        }
                    }
                    else
                    {
                        res.Data = null;
                        res.isSuccess = true;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Project Task Not Found..!";

                        actionResult = Ok(res);
                    }
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Project Header Not Found..!";

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertProject")]
        public async Task<IActionResult> InsertProject(QueryModel<ProjectData> data)
        {
            ResultModel<QueryModel<ProjectData>> res = new ResultModel<QueryModel<ProjectData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectData>>($"api/ProjectPlanningDA/InsertProject", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectData>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateHeader")]
        public async Task<IActionResult> UpdateHeader(QueryModel<ProjectHeader> data)
        {
            ResultModel<QueryModel<ProjectHeader>> res = new ResultModel<QueryModel<ProjectHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectHeader>>($"api/ProjectPlanningDA/UpdateHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectHeader>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("AddTask")]
        public async Task<IActionResult> AddTask(QueryModel<List<ProjectTask>> data)
        {
            ResultModel<QueryModel<List<ProjectTask>>> res = new ResultModel<QueryModel<List<ProjectTask>>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<List<ProjectTask>>>($"api/ProjectPlanningDA/AddTask", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<List<ProjectTask>>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

    }
}

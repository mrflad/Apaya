using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.ProjectPlanning;
using SCFacade.Models.Stream;
using System.Net.Http.Json;

namespace SCFacade.Controllers
{
    [Route("api/ProjectPlanningFacade")]
    //[Authorize]
    [ApiController]
    public class ProjectPlanningController : Controller
    {
        private readonly HttpClient _http;

        public ProjectPlanningController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:SCBR"));
        }

        [HttpGet("GetMasterProject")]
        public async Task<IActionResult> GetMasterProject()
        {
            ResultModel<List<MasterProject>> res = new ResultModel<List<MasterProject>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterProject>>>($"api/ProjectPlanningBR/GetMasterProject");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterUser>>>($"api/ProjectPlanningBR/GetMasterUser");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterTask>>>($"api/ProjectPlanningBR/GetMasterTask");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterTask>>>($"api/ProjectPlanningBR/GetMasterTaskByProject/{ProjectId}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterSite>>>($"api/ProjectPlanningBR/GetMasterSite");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ProjectHeader>>>($"api/ProjectPlanningBR/GetProjectHeader/{Username}");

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
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanningBR/GetProjectHeader2", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanningBR/GetProjectHeader2TotalRow", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanningBR/GetProjectHeader3", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanningBR/GetProjectHeader3TotalRow", data);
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
                var result = await _http.GetFromJsonAsync<ResultModel<ProjectData>>($"api/ProjectPlanningBR/GetProjectTask/{IdProjectHeader}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<ProjectDataDetail>>($"api/ProjectPlanningBR/GetProjectDetail/{IdProjectHeader}/{IdProjectTask}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/ProjectPlanningBR/GetProjectDetailFile/{IdFile}");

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

        [HttpPost("UpdateProjectHeaderStatus")]
        public async Task<IActionResult> UpdateProjectHeaderStatus(QueryModel<ProjectHeader> data)
        {
            ResultModel<QueryModel<ProjectHeader>> res = new ResultModel<QueryModel<ProjectHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectHeader>>($"api/ProjectPlanningBR/UpdateProjectHeaderStatus", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectTask>>($"api/ProjectPlanningBR/UpdateProjectTaskStatus", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectTask>>($"api/ProjectPlanningBR/UpdateProjectTaskData", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectDetail2>>($"api/ProjectPlanningBR/UpdateProjectDetailStatus", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectHeader>>($"api/ProjectPlanningBR/InsertProjectHeader", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<List<ProjectTask>>>($"api/ProjectPlanningBR/InsertProjectTask", data);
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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectDetail>>($"api/ProjectPlanningBR/InsertProjectDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectDetail>>>();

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

        [HttpPost("InsertProject")]
        public async Task<IActionResult> InsertProject(QueryModel<ProjectData> data)
        {
            ResultModel<QueryModel<ProjectData>> res = new ResultModel<QueryModel<ProjectData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectData>>($"api/ProjectPlanningBR/InsertProject", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectHeader>>($"api/ProjectPlanningBR/UpdateHeader", data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<List<ProjectTask>>>($"api/ProjectPlanningBR/AddTask", data);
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

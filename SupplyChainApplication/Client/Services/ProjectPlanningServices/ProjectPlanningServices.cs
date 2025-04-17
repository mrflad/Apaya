using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ProjectPlanning;
using SupplyChainApplication.Shared.MainModel.Stream;
using System.Net.Http.Json;


namespace SupplyChainApplication.Client.Services.ProjectPlanningServices
{
    public class ProjectPlanningServices : IProjectPlanningServices
    {
        private readonly HttpClient _http;
        public ProjectPlanningServices(HttpClient http)
        {
            _http = http;
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task<ResultModel<List<MasterProject>>> GetMasterProject()
        {
            ResultModel<List<MasterProject>> res = new ResultModel<List<MasterProject>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterProject>>>($"api/ProjectPlanning/GetMasterProject");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<MasterUser>>> GetMasterUser()
        {
            ResultModel<List<MasterUser>> res = new ResultModel<List<MasterUser>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterUser>>>($"api/ProjectPlanning/GetMasterUser");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<MasterTask>>> GetMasterTask()
        {
            ResultModel<List<MasterTask>> res = new ResultModel<List<MasterTask>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterTask>>>($"api/ProjectPlanning/GetMasterTask");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<MasterTask>>> GetMasterTaskByProject(string ProjectId)
        {
            ResultModel<List<MasterTask>> res = new ResultModel<List<MasterTask>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterTask>>>($"api/ProjectPlanning/GetMasterTaskByProject/{ProjectId}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<MasterSite>>> GetMasterSite()
        {
            ResultModel<List<MasterSite>> res = new ResultModel<List<MasterSite>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<MasterSite>>>($"api/ProjectPlanning/GetMasterSite");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<ProjectHeader>>> GetProjectHeader(string Username)
        {
            ResultModel<List<ProjectHeader>> res = new ResultModel<List<ProjectHeader>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ProjectHeader>>>($"api/ProjectPlanning/GetProjectHeader/{Username}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<List<ProjectHeader>>> GetProjectHeader2(QueryModel<ProjectPagingFilter> data)
        {
            ResultModel<List<ProjectHeader>> res = new ResultModel<List<ProjectHeader>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanning/GetProjectHeader2", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ProjectHeader>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<int?>> GetProjectHeader2TotalRow(QueryModel<ProjectPagingFilter> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanning/GetProjectHeader2TotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<List<ProjectHeader>>> GetProjectHeader3(QueryModel<ProjectPagingFilter> data)
        {
            ResultModel<List<ProjectHeader>> res = new ResultModel<List<ProjectHeader>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanning/GetProjectHeader3", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ProjectHeader>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<int?>> GetProjectHeader3TotalRow(QueryModel<ProjectPagingFilter> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectPagingFilter>>($"api/ProjectPlanning/GetProjectHeader3TotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<ProjectData>> GetProjectTask(string IdProjectHeader)
        {
            ResultModel<ProjectData> res = new ResultModel<ProjectData>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ProjectData>>($"api/ProjectPlanning/GetProjectTask/{IdProjectHeader}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<ProjectDataDetail>> GetProjectDetail(string IdProjectHeader, string IdProjectTask)
        {
            ResultModel<ProjectDataDetail> res = new ResultModel<ProjectDataDetail>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ProjectDataDetail>>($"api/ProjectPlanning/GetProjectDetail/{IdProjectHeader}/{IdProjectTask}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<StreamData>> GetProjectDetailFile(string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/ProjectPlanning/GetProjectDetailFile/{IdFile}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<QueryModel<ProjectHeader>>> UpdateProjectHeaderStatus(QueryModel<ProjectHeader> data)
        {
            ResultModel<QueryModel<ProjectHeader>> res = new ResultModel<QueryModel<ProjectHeader>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectHeader>>("api/ProjectPlanning/UpdateProjectHeaderStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectHeader>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<ProjectTask>>> UpdateProjectTaskStatus(QueryModel<ProjectTask> data)
        {
            ResultModel<QueryModel<ProjectTask>> res = new ResultModel<QueryModel<ProjectTask>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectTask>>("api/ProjectPlanning/UpdateProjectTaskStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectTask>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<ProjectTask>>> UpdateProjectTaskData(QueryModel<ProjectTask> data)
        {
            ResultModel<QueryModel<ProjectTask>> res = new ResultModel<QueryModel<ProjectTask>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectTask>>("api/ProjectPlanning/UpdateProjectTaskData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectTask>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<ProjectDetail2>>> UpdateProjectDetailStatus(QueryModel<ProjectDetail2> data)
        {
            ResultModel<QueryModel<ProjectDetail2>> res = new ResultModel<QueryModel<ProjectDetail2>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectDetail2>>("api/ProjectPlanning/UpdateProjectDetailStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectDetail2>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<ProjectData>>> InsertProject(QueryModel<ProjectData> data)
        {
            ResultModel<QueryModel<ProjectData>> res = new ResultModel<QueryModel<ProjectData>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectData>>("api/ProjectPlanning/InsertProject", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectData>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<ProjectDetail>>> InsertProjectDetail(QueryModel<ProjectDetail> data)
        {
            ResultModel<QueryModel<ProjectDetail>> res = new ResultModel<QueryModel<ProjectDetail>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectDetail>>("api/ProjectPlanning/InsertProjectDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectDetail>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<ProjectHeader>>> UpdateHeader(QueryModel<ProjectHeader> data)
        {
            ResultModel<QueryModel<ProjectHeader>> res = new ResultModel<QueryModel<ProjectHeader>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ProjectHeader>>("api/ProjectPlanning/UpdateHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ProjectHeader>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<List<ProjectTask>>>> AddTask(QueryModel<List<ProjectTask>> data)
        {
            ResultModel<QueryModel<List<ProjectTask>>> res = new ResultModel<QueryModel<List<ProjectTask>>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<List<ProjectTask>>>("api/ProjectPlanning/AddTask", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<List<ProjectTask>>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

    }
}

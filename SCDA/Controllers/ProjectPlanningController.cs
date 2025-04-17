using Microsoft.AspNetCore.Mvc;
using SCDA.Models.DbModel;
using SCDA.Models;
using SCDA.Models.ProjectPlanning;
using SCDA.Services;
using System.Data;
using static System.Net.WebRequestMethods;
using System.Collections.Generic;
using SCDA.Models.Stream;

namespace SCDA.Controllers
{
    [Route("api/ProjectPlanningDA")]
    [ApiController]
    public class ProjectPlanningController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;
        private readonly string _RowsOfPageProjectPlanning;
        ProjectPlanningService ProjectPlanningService = new ProjectPlanningService();

        public ProjectPlanningController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCDB");
            _RowsOfPageProjectPlanning = config.GetValue<string>("Paging:RowsOfPageProjectPlanning");
        }

        [HttpGet("GetMasterProject")]
        public async Task<IActionResult> GetMasterProject()
        {
            ResultModel<List<MasterProject>> res = new ResultModel<List<MasterProject>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<MasterProject> Data = new List<MasterProject>();

            try
            {
                HeaderData = ProjectPlanningService.GetMasterProject(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        MasterProject tmp = new MasterProject();
                        tmp.IdProject = Convert.ToInt32(dt["IdProject"]);
                        tmp.ProjectName = dt["ProjectName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<MasterUser> Data = new List<MasterUser>();

            try
            {
                HeaderData = ProjectPlanningService.GetMasterUser(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        MasterUser tmp = new MasterUser();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.Username = dt["Username"].ToString();
                        tmp.Position = dt["Position"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<MasterTask> Data = new List<MasterTask>();

            try
            {
                HeaderData = ProjectPlanningService.GetMasterTask(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        MasterTask tmp = new MasterTask();
                        tmp.IdTask = Convert.ToInt32(dt["IdTask"]);
                        tmp.TaskName = dt["TaskName"].ToString();
                        tmp.IdMasterProject = Convert.ToInt32(dt["IdMasterProject"]);
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<MasterTask> Data = new List<MasterTask>();

            try
            {
                HeaderData = ProjectPlanningService.GetMasterTaskByProject(_conString, ProjectId);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        MasterTask tmp = new MasterTask();
                        tmp.IdTask = Convert.ToInt32(dt["IdTask"]);
                        tmp.TaskName = dt["TaskName"].ToString();
                        tmp.IdMasterProject = Convert.ToInt32(dt["IdMasterProject"]);
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<MasterSite> Data = new List<MasterSite>();

            try
            {
                HeaderData = ProjectPlanningService.GetMasterSite(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        MasterSite tmp = new MasterSite();
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                        tmp.SiteName = dt["SiteName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<ProjectHeader> Data = new List<ProjectHeader>();

            try
            {
                HeaderData = ProjectPlanningService.GetProjectHeader(_conString, Username);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ProjectHeader tmp = new ProjectHeader();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.ProjectName = dt["ProjectName"].ToString();
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.City = dt["City"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.ProjectStart = Convert.ToDateTime(dt["ProjectStart"]);
                        tmp.ProjectEnd = Convert.ToDateTime(dt["ProjectEnd"]);
                        tmp.Percentage = Convert.ToInt32(dt["Percentage"]);
                        tmp.Description = dt["Description"].ToString();
                        tmp.RejectNote = dt["RejectNote"].ToString();
                        tmp.CreatedBy = dt["CreatedBy"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<ProjectHeader> Data = new List<ProjectHeader>();

            try
            {
                HeaderData = ProjectPlanningService.GetProjectHeader2(_conString, data.Data.Username, data.Data.PageNumber, _RowsOfPageProjectPlanning, data.Data.Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ProjectHeader tmp = new ProjectHeader();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.ProjectName = dt["ProjectName"].ToString();
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.City = dt["City"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.ProjectStart = Convert.ToDateTime(dt["ProjectStart"]);
                        tmp.ProjectEnd = Convert.ToDateTime(dt["ProjectEnd"]);
                        tmp.Percentage = Convert.ToInt32(dt["Percentage"]);
                        tmp.Description = dt["Description"].ToString();
                        tmp.RejectNote = dt["RejectNote"].ToString();
                        tmp.CreatedBy = dt["CreatedBy"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ProjectPlanningService.GetProjectHeader2TotalRow(_conString, data.Data.Username, _RowsOfPageProjectPlanning, data.Data.Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ListData = Convert.ToInt32(dt["NumberRows"]);
                    }

                    res.Data = ListData;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<ProjectHeader> Data = new List<ProjectHeader>();

            try
            {
                HeaderData = ProjectPlanningService.GetProjectHeader3(_conString, data.Data.Username, data.Data.PageNumber, _RowsOfPageProjectPlanning, data.Data.Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ProjectHeader tmp = new ProjectHeader();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.ProjectName = dt["ProjectName"].ToString();
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.City = dt["City"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.ProjectStart = Convert.ToDateTime(dt["ProjectStart"]);
                        tmp.ProjectEnd = Convert.ToDateTime(dt["ProjectEnd"]);
                        tmp.Percentage = Convert.ToInt32(dt["Percentage"]);
                        tmp.Description = dt["Description"].ToString();
                        tmp.RejectNote = dt["RejectNote"].ToString();
                        tmp.CreatedBy = dt["CreatedBy"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ProjectPlanningService.GetProjectHeader3TotalRow(_conString, data.Data.Username, _RowsOfPageProjectPlanning, data.Data.Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ListData = Convert.ToInt32(dt["NumberRows"]);
                    }

                    res.Data = ListData;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            ProjectData Data = new ProjectData();

            try
            {
                HeaderData = ProjectPlanningService.GetProjectTask(_conString, IdProjectHeader);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ProjectHeader tmp = new ProjectHeader();
                        tmp.ProjectName = dt["ProjectName"].ToString();
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.StatusName = dt["StatusNameProject"].ToString();
                        tmp.ProjectStart = Convert.ToDateTime(dt["ProjectStart"]);
                        tmp.ProjectEnd = Convert.ToDateTime(dt["ProjectEnd"]);
                        tmp.Description = dt["DescriptionProject"].ToString();
                        tmp.CreatedBy = dt["CreatedBy"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatusProject"]);
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.City = dt["City"].ToString();
                        tmp.IdMasterProject = Convert.ToInt32(dt["IdMasterProject"]);

                        ProjectTask tmp2 = new ProjectTask();
                        tmp2.Id = Convert.ToInt32(dt["Id"]);
                        tmp2.IdMasterTask = Convert.ToInt32(dt["IdMasterTask"]);
                        tmp2.TaskName = dt["TaskName"].ToString();
                        tmp2.IdProjectHeader = Convert.ToInt32(dt["IdProjectHeader"]);
                        tmp2.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp2.StatusName = dt["StatusName"].ToString();
                        tmp2.TaskStart = Convert.ToDateTime(dt["TaskStart"]);
                        tmp2.TaskEnd = Convert.ToDateTime(dt["TaskEnd"]);
                        tmp2.Percentage = Convert.ToInt32(dt["Percentage"]);
                        tmp2.Description = dt["Description"].ToString();
                        tmp2.TaskAssignUser = dt["TaskAssignUser"].ToString();
                        tmp2.RespectivePIC = dt["RespectivePIC"].ToString();
                        tmp2.MaxDateUpload = dt["MaxDateUpload"] as DateTime? ?? DateTime.MinValue;
                        tmp2.RejectNote = dt["RejectNote"].ToString();

                        Data.ProjectHeader = tmp;
                        Data.ProjectTask.Add(tmp2);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            ProjectDataDetail Data = new ProjectDataDetail();

            try
            {
                HeaderData = ProjectPlanningService.GetProjectDetail(_conString, IdProjectHeader, IdProjectTask);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ProjectDetail tmp = new ProjectDetail();

                        var GetDataId = Data.ProjectDetail.Where(id => id.Id == Convert.ToInt32(dt["Id"])).FirstOrDefault();

                        if (GetDataId == null)
                        {
                            tmp.Id = Convert.ToInt32(dt["Id"]);
                            tmp.DetailDate = Convert.ToDateTime(dt["DetailDate"]);
                            tmp.Description = dt["Description"].ToString();
                            tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                            tmp.StatusName = dt["StatusName"].ToString();

                            ProjectDetailFile tmpFile = new ProjectDetailFile();

                            tmpFile.IdFile = (dt["IdFile"] != DBNull.Value) ? Convert.ToInt32(dt["IdFile"]) : 0;
                            tmpFile.IdProjectDetail = (dt["IdProjectDetail"] != DBNull.Value) ? Convert.ToInt32(dt["IdProjectDetail"]) : 0;
                            tmpFile.FileName = (dt["FileName"] != DBNull.Value) ? dt["FileName"].ToString() : string.Empty;
                            tmpFile.FilePath = (dt["FilePath"] != DBNull.Value) ? dt["FilePath"].ToString() : string.Empty;

                            tmp.DetailFiles.Add(tmpFile);
                            Data.ProjectDetail.Add(tmp);
                        }
                        else
                        {
                            ProjectDetailFile tmpFile = new ProjectDetailFile();

                            tmpFile.IdFile = (dt["IdFile"] != DBNull.Value) ? Convert.ToInt32(dt["IdFile"]) : 0;
                            tmpFile.IdProjectDetail = (dt["IdProjectDetail"] != DBNull.Value) ? Convert.ToInt32(dt["IdProjectDetail"]) : 0;
                            tmpFile.FileName = (dt["FileName"] != DBNull.Value) ? dt["FileName"].ToString() : string.Empty;
                            tmpFile.FilePath = (dt["FilePath"] != DBNull.Value) ? dt["FilePath"].ToString() : string.Empty;

                            GetDataId.DetailFiles.Add(tmpFile);

                        }

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            StreamData Data = new StreamData();
            DataTable HeaderData = new DataTable();
            IActionResult? actionResult = null;


            try
            {
                HeaderData = ProjectPlanningService.GetProjectDetailFile(IdFile, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Data.fileName = dt["FileName"].ToString();
                        Data.fileType = dt["FileType"].ToString();
                        Data.filePath = dt["FilePath"].ToString();
                        Data.fileSize = Convert.ToInt64(dt["FileSize"]);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
                bool val = ProjectPlanningService.UpdateProjectHeaderStatus(data, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("UpdateProjectTaskStatus")]
        public async Task<IActionResult> UpdateProjectTaskStatus(QueryModel<ProjectTask> data)
        {
            ResultModel<QueryModel<ProjectTask>> res = new ResultModel<QueryModel<ProjectTask>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ProjectPlanningService.UpdateProjectTaskStatus(data, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("UpdateProjectTaskData")]
        public async Task<IActionResult> UpdateProjectTaskData(QueryModel<ProjectTask> data)
        {
            ResultModel<QueryModel<ProjectTask>> res = new ResultModel<QueryModel<ProjectTask>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ProjectPlanningService.UpdateProjectTaskData(data, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("UpdateProjectDetailStatus")]
        public async Task<IActionResult> UpdateProjectDetailStatus(QueryModel<ProjectDetail2> data)
        {
            ResultModel<QueryModel<ProjectDetail2>> res = new ResultModel<QueryModel<ProjectDetail2>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ProjectPlanningService.UpdateProjectDetailStatus(data, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("InsertProjectHeader")]
        public async Task<IActionResult> InsertProjectHeader(QueryModel<ProjectHeader> data)
        {
            ResultModel<QueryModel<ProjectHeader>> res = new ResultModel<QueryModel<ProjectHeader>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ProjectPlanningService.InsertProjectHeader(data, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("InsertProjectTask")]
        public async Task<IActionResult> InsertProjectTask(QueryModel<List<ProjectTask>> data)
        {
            ResultModel<QueryModel<List<ProjectTask>>> res = new ResultModel<QueryModel<List<ProjectTask>>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {

                DataTable GetData = ProjectPlanningService.ListToDataTable<ProjectTask>(data.Data, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = ProjectPlanningService.InsertProjectTask(GetData, data.userEmail, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("InsertProjectDetail")]
        public async Task<IActionResult> InsertProjectDetail(QueryModel<ProjectDetail> data)
        {
            ResultModel<QueryModel<ProjectDetail>> res = new ResultModel<QueryModel<ProjectDetail>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;
            List<ProjectDetailFile> NewData = new List<ProjectDetailFile>();

            try
            {

                bool val = ProjectPlanningService.InsertProjectDetail(data, ProjectPlanningService.ListToDataTable<ProjectDetailFile>(data.Data.DetailFiles, data.userEmail,
                data.userAction, data.userActionDate, ""), _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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
                DataTable GetData = ProjectPlanningService.ListToDataTable<ProjectTask>(data.Data.ProjectTask, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = ProjectPlanningService.InsertProject(data, GetData, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("UpdateHeader")]
        public async Task<IActionResult> UpdateHeader(QueryModel<ProjectHeader> data)
        {
            ResultModel<QueryModel<ProjectHeader>> res = new ResultModel<QueryModel<ProjectHeader>>();
            ActionResult actionResult = null;
            try
            {
                bool val = ProjectPlanningService.UpdateHeader(data, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch(Exception ex)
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
                DataTable GetData = ProjectPlanningService.ListToDataTable<ProjectTask>(data.Data, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = ProjectPlanningService.AddTask( GetData, data.userEmail, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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
    }
}

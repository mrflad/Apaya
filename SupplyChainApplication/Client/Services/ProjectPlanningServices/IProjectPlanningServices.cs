using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ProjectPlanning;
using SupplyChainApplication.Shared.MainModel.Stream;

namespace SupplyChainApplication.Client.Services.ProjectPlanningServices
{
    public interface IProjectPlanningServices
    {
        Task<ResultModel<List<MasterProject>>> GetMasterProject();

        Task<ResultModel<List<MasterUser>>> GetMasterUser();

        Task<ResultModel<List<MasterTask>>> GetMasterTask();
        Task<ResultModel<List<MasterTask>>> GetMasterTaskByProject(string ProjectId);

        Task<ResultModel<List<MasterSite>>> GetMasterSite();

        Task<ResultModel<List<ProjectHeader>>> GetProjectHeader(string Username);

        Task<ResultModel<List<ProjectHeader>>> GetProjectHeader2(QueryModel<ProjectPagingFilter> data);

        Task<ResultModel<int?>> GetProjectHeader2TotalRow(QueryModel<ProjectPagingFilter> data);

        Task<ResultModel<List<ProjectHeader>>> GetProjectHeader3(QueryModel<ProjectPagingFilter> data);

        Task<ResultModel<int?>> GetProjectHeader3TotalRow(QueryModel<ProjectPagingFilter> data);

        Task<ResultModel<ProjectData>> GetProjectTask(string IdProjectHeader);

        Task<ResultModel<ProjectDataDetail>> GetProjectDetail(string IdProjectHeader, string IdProjectTask);

        Task<ResultModel<StreamData>> GetProjectDetailFile(string IdFile);

        Task<ResultModel<QueryModel<ProjectHeader>>> UpdateProjectHeaderStatus(QueryModel<ProjectHeader> data);

        Task<ResultModel<QueryModel<ProjectTask>>> UpdateProjectTaskStatus(QueryModel<ProjectTask> data);

        Task<ResultModel<QueryModel<ProjectTask>>> UpdateProjectTaskData(QueryModel<ProjectTask> data);

        Task<ResultModel<QueryModel<ProjectDetail2>>> UpdateProjectDetailStatus(QueryModel<ProjectDetail2> data);

        Task<ResultModel<QueryModel<ProjectData>>> InsertProject(QueryModel<ProjectData> data);

        Task<ResultModel<QueryModel<ProjectDetail>>> InsertProjectDetail(QueryModel<ProjectDetail> data);

        Task<ResultModel<QueryModel<ProjectHeader>>> UpdateHeader(QueryModel<ProjectHeader> data);

        Task<ResultModel<QueryModel<List<ProjectTask>>>> AddTask(QueryModel<List<ProjectTask>> data);
    }
}

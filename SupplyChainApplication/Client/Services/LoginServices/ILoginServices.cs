using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Login;

namespace SupplyChainApplication.Client.Services.LoginServices
{
    public interface ILoginServices
    {
        //private List<FacadeUserModuleResp> module = new();
        public ActiveUser? activeUser { get; set; }
        public List<FacadeUserModuleResp>? moduleList { get; set; }

        public List<ModuleCategory> userModuleCategories { get; set; }
        public List<ChildApplication>? childApplications { get; set; }
        public List<LocationResp> locationsList { get; set; }
        public string locationName { get; set; }


        Task<ResultModel<FacadeLoginResponse>> smsApiFacadeLogin(FacadeLogin data);
        Task<ResultModel<List<FacadeUserModuleResp>>> frameworkApiFacadeModule(FacadeUserModule data, string token);
        Task<ResultModel<UserPrivilegesResp>> frameworkApiFacadePrivilege(UserPrivileges data, string token);

        Task<ResultModel<List<UserPrivilegesResp>>> frameworkApiFacadePrivilege2(List<UserPrivileges> data, string token);

        Task<ResultModel<List<LocationResp>>> getCompanyLocation(Location data);

        Task<ResultModel<CategoryResponse>> GetUserCategoryMD(string token);
    }
}

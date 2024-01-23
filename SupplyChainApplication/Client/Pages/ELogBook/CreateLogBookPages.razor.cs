using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.ELogBook;
using SupplyChainApplication.Shared.MainModel.Login;

namespace SupplyChainApplication.Client.Pages.ELogBook
{
    public partial class CreateLogBookPages : ComponentBase
    {
        public string? alertMessage = "";
        private LogBook LB = new LogBook();
        List<LogBookFile> DataFile = new List<LogBookFile>();
        private Guid inputFileId = Guid.NewGuid();
        private bool isModalVisible = false;
        private bool userChoice;
        private bool isConfirmButtonClicked = false;
        private bool isLoading = false;
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        int IdSiteData = 0;
        string SiteNameData = ""; 

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            await LoadData();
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

        private async Task LoadData()
        {
            if (loginService.activeUser.location != string.Empty)
            {
                IdSiteData = Convert.ToInt32(loginService.activeUser.location);
                SiteNameData = loginService.locationName;
            }
            StateHasChanged();
        }

        private async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            try
            {
                DataFile.Clear();
                alertMessage = string.Empty;
                long totalSize = 0;
                foreach (var file in e.GetMultipleFiles())
                {
                    if (file.Size <= 5242880)
                    {
                        LogBookFile newData = new LogBookFile();

                        var datafile = file.OpenReadStream(5242880);
                        var fileBytes = new byte[datafile.Length];
                        await datafile.ReadAsync(fileBytes, 0, (int)fileBytes.Length);

                        newData.fileContent = fileBytes;
                        newData.FileName = file.Name;
                        newData.Size = file.Size;
                        newData.FileType = file.ContentType;

                        DataFile.Add(newData);
                        totalSize += file.Size;
                    }
                    else
                    {
                        DataFile.Clear();
                        alertMessage = "The data file must not exceed 5 MB.";
                        break;
                    }
                }

                if (totalSize > 5242880)
                {
                    DataFile.Clear();
                    alertMessage = "The total size of all files must not exceed 5 MB.";
                }

            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }

            StateHasChanged();
        }

        private void SaveAsync()
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;
            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == true)
            {
                await SaveData();
            }

            isModalVisible = false;
            isConfirmButtonClicked = false;
            StateHasChanged();

        }

        private async Task SaveData()
        {
            isLoading = true;
            try
            {
                if (LB.EventDetail != "")
                {
                    QueryModel<LogBookData> Data = new QueryModel<LogBookData>();
                    Data.Data = new LogBookData();

                    if (DataFile.Count != 0)
                    {
                        Data.Data.LogBookFile = DataFile;
                    }

                    Data.Data.LogBook.IdSite = IdSiteData;
                    Data.Data.LogBook.SiteName = SiteNameData;
                    Data.Data.LogBook.EventDetail = LB.EventDetail.Replace("'", "");
                    Data.userEmail = loginService.activeUser.userName;
                    var result = await LogBookServices.InsertLogBook(Data, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        navigate.NavigateTo($"/SummaryLogBook");
                    }
                    else
                    {
                        alertMessage = result.ErrorMessage;

                    }
                }
                else
                {
                    alertMessage = "Kronologi harus terisi..!";
                }


            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }

        private void ClearData()
        {
            try
            {
                LB = new LogBook();
                inputFileId = Guid.NewGuid();
                DataFile.Clear();
                alertMessage = "";
            }
            catch (Exception ex)
            { 
                alertMessage = ex.Message;
            }
        }

    }
}

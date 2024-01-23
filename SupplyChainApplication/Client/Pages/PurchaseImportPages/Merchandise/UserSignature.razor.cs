using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.DbModel;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Globalization;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2013.Excel;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Microsoft.JSInterop;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise
{
    public partial class UserSignature : ComponentBase
    {
        private string UsernameAdd;

        private string Username;
        private string FileName;
        private int IdData;
        private bool userChoice;


        public string alertMessage;
        IBrowserFile FileVendorTTD;
        IBrowserFile FileVendorTTDAdd;
        IBrowserFile FileVendorTTDEdit;
        private bool isModalVisible = false;
        private bool isConfirmButtonClicked = false;
        private Guid inputFileId = Guid.NewGuid();
        private Guid inputFileIdAdd = Guid.NewGuid();
        private bool isLoading = false;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        public List<ImportDataUserSignature> FileResult = new List<ImportDataUserSignature>();


        IJSObjectReference _jsModule;

        private List<fundReturnFilterValue> advanceFilter = new();
        private bool isAdvancedFilterActive { get; set; } = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "OR";
        private int fundReturnPageActive = 0;

        public class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }




        public async Task OnInputFileChangeAdd(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = "";

            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    alertMessage = "Maximum File Size 5Mb !";
                }
                else
                {
                    Regex regex = new Regex(".+\\.jpg", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        alertMessage = "Only JPG File !";
                    }
                    else
                    {
                        FileVendorTTDAdd = e.File;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        public async Task OnInputFileChangeEdit(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = "";

            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    alertMessage = "Maximum File Size 5Mb !";
                }
                else
                {
                    Regex regex = new Regex(".+\\.jpg", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        alertMessage = "Only JPG File !";
                    }
                    else
                    {
                        FileVendorTTDEdit = e.File;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            fuelStockPageActive = 1;
            var restRow = await PurchaseImportServices.GetUserSignatureTotalRow(loginService.activeUser.token, "|*|");
            fuelStockNumberofPages = restRow.Data;
            await LoadData("|*|");
            isLoading = false;
            StateHasChanged();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/UserSignature")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/UserSignature")).moduleId);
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

        private async Task LoadData(string Filter)
        {

            FileResult.Clear();
            var data = await PurchaseImportServices.GetUserSignature(loginService.activeUser.token, fuelStockPageActive.ToString(), Filter);
            if (data.Data != null)
            {
                foreach (var item in data.Data)
                {
                    if (item != null)
                    {
                        FileResult.Add(item);
                    }
                }
            }
            StateHasChanged();
        }

        private void ApproveHeaderAsync()
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;
            StateHasChanged();
        }

        private void Clear()
        {
            isLoading = true;
            inputFileIdAdd = Guid.NewGuid();
            UsernameAdd = "";
            alertMessage = "";
            FileVendorTTDAdd = null;
            isLoading = false;
            StateHasChanged();
        }

        private void EditUser(string username)
        {
            FileVendorTTDEdit = null;
            inputFileId = Guid.NewGuid();
            var index = FileResult.FindIndex(detail => detail.Username == username);
            if (index >= 0)
            {
                var detail = FileResult[index];
                Username = detail.Username;
                FileName = detail.Stream.fileName;
                IdData = detail.Id;

                StateHasChanged();
            }
        }

        private async Task SaveData()
        {
            isLoading = true;

            try
            {
                var datafile = FileVendorTTDAdd.OpenReadStream();
                var fileBytes = new byte[datafile.Length];
                await datafile.ReadAsync(fileBytes, 0, (int)fileBytes.Length);

                QueryModel<ImportDataUserSignature> Import = new QueryModel<ImportDataUserSignature>();
                Import.Data = new ImportDataUserSignature();

                if (UsernameAdd != "" && FileVendorTTDAdd != null)
                {
                    Import.Data.Username = UsernameAdd;
                    Import.Data.Stream.fileContent = fileBytes;
                    Import.Data.Stream.fileSize = FileVendorTTDAdd.Size;
                    Import.Data.Stream.fileName = FileVendorTTDAdd.Name;
                    Import.Data.Stream.fileType = FileVendorTTDAdd.ContentType;
                    Import.userEmail = loginService.activeUser.userName;
                    Import.userAction = "I";
                    Import.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.InsertUserSignature(Import, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        alertMessage = result.ErrorMessage;
                        UsernameAdd = "";
                        FileVendorTTDAdd = null;
                        LoadData("|*|");
                    }
                    else
                    {
                        alertMessage = result.ErrorMessage;
                        UsernameAdd = "";
                        FileVendorTTDAdd = null;
                        StateHasChanged();

                    }
                }
                else
                {
                    alertMessage = "No Data..!";
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
                throw;
            }
            isLoading = false;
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
            StateHasChanged();

        }

        private string GetImageDataUrl(byte[] imageData)
        {
            if (imageData != null)
            {
                var base64String = Convert.ToBase64String(imageData);
                return $"data:image/jpeg;base64,{base64String}";
            }

            return string.Empty;
        }

        private async Task SaveRevise()
        {
            isLoading = true;
            QueryModel<ImportData> Revise = new QueryModel<ImportData>();
            Revise.Data = new ImportData();

            try
            {
                if ( FileVendorTTDEdit != null)
                {
                    var datafile = FileVendorTTDEdit.OpenReadStream();
                    var fileBytes = new byte[datafile.Length];
                    await datafile.ReadAsync(fileBytes, 0, (int)fileBytes.Length);

                    QueryModel<ImportDataUserSignature> Import = new QueryModel<ImportDataUserSignature>();
                    Import.Data = new ImportDataUserSignature();

                    Import.Data.Id = IdData;
                    Import.Data.Username = Username;
                    Import.Data.Stream.fileContent = fileBytes;
                    Import.Data.Stream.fileSize = FileVendorTTDEdit.Size;
                    Import.Data.Stream.fileName = FileVendorTTDEdit.Name;
                    Import.Data.Stream.fileType = FileVendorTTDEdit.ContentType;
                    Import.userEmail = loginService.activeUser.userName;
                    Import.userAction = "U";
                    Import.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.EditMasterUserSignature(Import, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        alertMessage = result.ErrorMessage;
                        UsernameAdd = "";
                        FileVendorTTDAdd = null;
                        LoadData("|*|");
                    }
                    else
                    {
                        alertMessage = result.ErrorMessage;
                        UsernameAdd = "";
                        FileVendorTTDAdd = null;
                        StateHasChanged();

                    }
                }
                else
                {
                    alertMessage = "No Data..!";
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
                throw;
            }
            isLoading = false;
            StateHasChanged();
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
                    if (fil.type.Equals("Username"))
                    {
                        compileCond += $"Username LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
                await LoadData("|*|");
            }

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
                        if (fil.type.Equals("Username"))
                        {
                            compileCond += $"Username LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(compileCond);


                    var frpz = await PurchaseImportServices.GetUserSignatureTotalRow(loginService.activeUser.token, compileCond);
                    fuelStockNumberofPages = frpz.Data;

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
                isLoading = false;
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
                QueryModel<string> param = new();


                var restRow = await PurchaseImportServices.GetUserSignatureTotalRow(loginService.activeUser.token, "|*|");
                fuelStockNumberofPages = restRow.Data;

                await LoadData("|*|");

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
    }
}

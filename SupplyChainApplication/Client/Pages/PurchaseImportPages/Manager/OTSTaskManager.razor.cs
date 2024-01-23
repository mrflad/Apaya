using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using System.Diagnostics.Contracts;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Manager
{
    public partial class OTSTaskManager : ComponentBase
    {
        public List<ImportHeader> FileResult = new List<ImportHeader>();
        public List<ImportTracking> StatusResult = new List<ImportTracking>();
        public string? alertMessage;
        public bool showModal = false;

        private List<int> selectedItems = new List<int>();

        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;
        private bool userChoice;
        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;

        private bool isLoading = false;

        IJSObjectReference _jsModule;

        string Remark = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();


        private List<fundReturnFilterValue> advanceFilter = new();
        private bool isAdvancedFilterActive { get; set; } = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;



        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/PurchaseImportPages/Manager/OTSTaskManager.razor.js");
            fuelStockPageActive = 1;
            var restRow = await PurchaseImportServices.GetImportTotalRow("11", loginService.activeUser.token, "|*|");
            fuelStockNumberofPages = restRow.Data;
            await LoadData("|*|");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/OutstandingTaskManager")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/OutstandingTaskManager")).moduleId);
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

        private void ShowModal()
        {
            showModal = true;
        }

        private void HideModal()
        {
            showModal = false;
        }

        private async Task GetDetail(string id)
        {
            string priv = "";
            if (userPriv.Contains("ED"))
            {
                priv = "ED";
            }
            else
            {
                priv = "VW";
            }
            navigate.NavigateTo($"/ImportDetail/{id}/{priv}");

        }

        private async Task LoadData(string Filter)
        {
            FileResult.Clear();
            selectedItems.Clear();
            var data = await PurchaseImportServices.GetImportHeader("11", loginService.activeUser.token, fuelStockPageActive.ToString(), Filter);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }
        }

        private void ApproveHeaderAsync()
        {
            if (selectedItems.Any())
            {
                isConfirmButtonClicked = true;
                isModalVisible = true;
                Remark = string.Empty;
            }
            else
            {
                alertMessage = "Please select the checkbox button first.!";
            }
            StateHasChanged();
        }

        private void RejectHeaderAsync()
        {
            if (selectedItems.Any())
            {
                isConfirmButtonClicked = false;
                isModalVisible = true;
                Remark = string.Empty;
            }
            else
            {
                alertMessage = "Please select the checkbox button first.!";

            }
            StateHasChanged();

        }

        private void ToggleSelection(int itemId, string isChecked)
        {
            selectedItems.Clear();
            if (isChecked == "True" && FileResult.Any(item => item.Id == itemId))
            {
                selectedItems.Add(itemId);
                alertMessage = null;
            }
            else if (isChecked == "False" && FileResult.Any(item => item.Id == itemId))
            {
                selectedItems.Remove(itemId);
                alertMessage = null;
            }
            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice, string remark)
        {
            alertMessageRemark = "";
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == true)
            {
                remarkReject = false;
                isModalVisible = false;
                await ConfirmAction(remark);
                await LoadData("|*|");
            }

            if (userChoice == true && isConfirmButtonClicked == false && remark.Replace(" ", "") != "")
            {
                remarkReject = false;
                isModalVisible = false;
                await RejectAction(remark);
                await LoadData("|*|");
            }
            else if (userChoice == true && isConfirmButtonClicked == false && remark.Replace(" ", "") == "")
            {
                isModalVisible = true;
                remarkReject = true;
                alertMessageRemark = "Remark Mandatory..!!";
            }

            if (userChoice == false)
            {
                remarkReject = false;
                isModalVisible = false;
                await LoadData("|*|");
            }

            StateHasChanged();

        }

        private async Task ConfirmAction(string remark)
        {
            isLoading = true;
            foreach (var idItem in selectedItems)
            {
                QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                HeaderData.Data = new ImportHeader();

                HeaderData.Data.Id = idItem;
                HeaderData.Data.Status = 12;
                HeaderData.Data.Remark = remark;
                HeaderData.userEmail = loginService.activeUser.userName;
                HeaderData.userAction = "U";
                HeaderData.userActionDate = DateTime.Now;
                var result = await PurchaseImportServices.EditImportHeaderStatus(HeaderData, loginService.activeUser.token);
                if (result.isSuccess == true)
                {
                    navigate.NavigateTo("/OutstandingTaskManager");
                }
                else
                {
                    alertMessage = result.ErrorMessage.ToString();
                }
            }
            isLoading = false;
        }

        private async Task RejectAction(string remark)
        {
            isLoading = true;
            foreach (var idItem in selectedItems)
            {
                QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                HeaderData.Data = new ImportHeader();

                HeaderData.Data.Id = idItem;
                HeaderData.Data.Status = 13;
                HeaderData.Data.Remark = remark;
                HeaderData.userEmail = loginService.activeUser.userName;
                HeaderData.userAction = "U";
                HeaderData.userActionDate = DateTime.Now;
                var result = await PurchaseImportServices.EditImportHeaderStatus(HeaderData, loginService.activeUser.token);
                if (result.isSuccess == true)
                {
                    navigate.NavigateTo("/OutstandingTask");

                }
                else
                {
                    alertMessage = result.ErrorMessage.ToString();
                }
            }
            isLoading = false;
        }

        private async void GetImportTracking(string id)
        {
            StatusResult.Clear();
            var data = await PurchaseImportServices.GetImportTracking(id, loginService.activeUser.token);
            foreach (var item in data.Data)
            {
                if (item != null)
                {
                    StatusResult.Add(item);
                }
            }
            StateHasChanged();
        }

        private async void DownloadFile(string id)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                var data = await PurchaseImportServices.GetImportFileById(id, loginService.activeUser.token);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data.fileContent);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", data.Data.fileName, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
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
                    if (fil.type.Equals("VendorName"))
                    {
                        compileCond += $"ih.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("CategoryName"))
                    {
                        compileCond += $"ih.CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("IdCode"))
                    {
                        compileCond += $"ih.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("SiteName"))
                    {
                        compileCond += $"ih.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Status"))
                    {
                        compileCond += $"mt.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
                        if (fil.type.Equals("VendorName"))
                        {
                            compileCond += $"ih.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("CategoryName"))
                        {
                            compileCond += $"ih.CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("IdCode"))
                        {
                            compileCond += $"ih.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("SiteName"))
                        {
                            compileCond += $"ih.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Status"))
                        {
                            compileCond += $"mt.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(compileCond);

                    var frpz = await PurchaseImportServices.GetImportTotalRow("11", loginService.activeUser.token, compileCond);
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

                var restRow = await PurchaseImportServices.GetImportTotalRow("11", loginService.activeUser.token, "|*|");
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

    public class fundReturnFilterValue
    {
        public string type { get; set; } = string.Empty;
        public string value { get; set; } = string.Empty;
    }
}

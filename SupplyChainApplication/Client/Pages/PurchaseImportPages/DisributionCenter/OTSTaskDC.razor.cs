using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.DbModel;
using Microsoft.JSInterop;
using System.Reflection.Emit;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.MainModel.Login;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.DisributionCenter
{
    public partial class OTSTaskDC : ComponentBase
    {
        public ImportHeaderPI FileResultPI = new ImportHeaderPI();
        public ImportHeaderPO FileResultPO = new ImportHeaderPO();
        public List<ImportHeader> FileResult = new List<ImportHeader>();
        public List<ImportTracking> StatusResult = new List<ImportTracking>();
        public string? alertMessage;
        public bool showModal = false;

        private List<int> selectedItems = new List<int>();

        //private bool isConfirmButtonClicked = false;
        private int isConfirmButtonClicked;
        private bool isModalVisible = false;
        private bool userChoice;
        private bool isWaiting = false;
        public bool ststusRecon = true;

        private bool isApproveDisabled = false;
        private string Remark = string.Empty;
        private bool isLoading = false;

        private List<fundReturnFilterValue> advanceFilter = new();
        private bool isAdvancedFilterActive { get; set; } = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        IJSObjectReference _jsModule;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/PurchaseImportPages/DisributionCenter/OTSTaskDC.razor.js");
            fuelStockPageActive = 1;
            var restRow = await PurchaseImportServices.GetImportTotalRow("14", loginService.activeUser.token, "|*|");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/OutstandingDC")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/OutstandingDC")).moduleId);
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
            FileResultPI = new ImportHeaderPI();
            FileResultPO = new ImportHeaderPO();
            selectedItems.Clear();

            var data = await PurchaseImportServices.GetImportHeader("14", loginService.activeUser.token, fuelStockPageActive.ToString(), Filter);
            if (data.Data != null)
            {
                foreach (var Header in data.Data)
                {
                    if (Header.ETD != DateTime.MinValue && Header.ETA != DateTime.MinValue)
                    {
                        FileResult.Add(Header);
                    }
                }
            }

            foreach (var dataId in FileResult)
            {
                //var dataPI = await PurchaseImportServices.GetImportPIHeader(dataId.Id.ToString(), loginService.activeUser.token);
                //if (dataPI.Data != null)
                //{
                //    foreach (var item in dataPI.Data)
                //    {
                //        if (item != null)
                //        {
                //            if (item.Status == 1)
                //            {
                //                FileResultPI = item;
                //            }
                //        }
                //    }
                //}

                //var dataPO = await PurchaseImportServices.GetImportPOHeader(dataId.Id.ToString(), loginService.activeUser.token);
                //if (dataPO.Data != null)
                //{
                //    foreach (var item in dataPO.Data)
                //    {
                //        if (item != null)
                //        {
                //            if (item.Status == 1)
                //            {
                //                FileResultPO = item;
                //            }
                //        }
                //    }
                //}
            }
            StateHasChanged();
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

        private void ApproveHeaderAsync()
        {
            if (selectedItems.Any())
            {
                isConfirmButtonClicked = 1;
                isModalVisible = true;
                Remark = string.Empty;
            }
            else
            {
                alertMessage = "Please select the checkbox button first.!";
            }
            StateHasChanged();
        }

        private void ToggleSelection(int IdData, string isChecked)
        {
            selectedItems.Clear();
            var dataHeader = FileResult.FirstOrDefault(id => id.Id == IdData);
            if (isChecked == "True" && dataHeader.Id != 0)
            {
                selectedItems.Add(IdData);
                alertMessage = null;

                if (dataHeader.Status == 10)
                {
                    isApproveDisabled = true;
                }
                else
                {
                    isApproveDisabled = false;
                }
            }
            else if (isChecked == "False" && dataHeader.Id != 0)
            {
                selectedItems.Remove(dataHeader.Id);
                alertMessage = null;
            }
            StateHasChanged();
        }


        private async Task HandleUserChoiceAsync(bool choice, string remark)
        {
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == 1)
            {
                await ConfirmAction(remark);
            }


            isModalVisible = false;

            await LoadData("|*|");
            StateHasChanged();

        }


        private async Task ConfirmAction(string remark)
        {
            foreach (var idItem in selectedItems)
            {
                QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                HeaderData.Data = new ImportHeader();

                HeaderData.Data.Id = idItem;
                HeaderData.Data.Status = 10;
                HeaderData.Data.Remark = remark;
                HeaderData.userEmail = loginService.activeUser.userName;
                HeaderData.userAction = "U";
                HeaderData.userActionDate = DateTime.Now;
                var result = await PurchaseImportServices.EditImportHeaderStatus(HeaderData, loginService.activeUser.token);
                if (result.isSuccess == true)
                {
                    var restRow = await PurchaseImportServices.GetImportTotalRow("14", loginService.activeUser.token, "|*|");
                    fuelStockNumberofPages = restRow.Data;
                }
            }
            StateHasChanged();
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
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }


            StateHasChanged();
        }

        private async void DownloadFilePI(string id, string IdVendor, string IdHeader)
        {
            alertMessage = null;
            try
            {
                var data = await PurchaseImportServices.GetImportFilePIById(id, IdVendor, IdHeader, loginService.activeUser.token);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data.fileContent);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", data.Data.fileName, streamRef);
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }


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
                    else if (fil.type.Equals("InvoiceNumber"))
                    {
                        compileCond += $"ipih.InvoiceNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("PONumber"))
                    {
                        compileCond += $"ipoh.PONumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
                        else if (fil.type.Equals("InvoiceNumber"))
                        {
                            compileCond += $"ipih.InvoiceNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("PONumber"))
                        {
                            compileCond += $"ipoh.PONumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    LoadData(compileCond);

                    var frpz = await PurchaseImportServices.GetImportTotalRow("14", loginService.activeUser.token, compileCond);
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

                var restRow = await PurchaseImportServices.GetImportTotalRow("14", loginService.activeUser.token, "|*|");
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

using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Client.Services.PurchaseImportServices;
using Microsoft.JSInterop;
using DocumentFormat.OpenXml.Drawing.Charts;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages
{
    public partial class SummaryPI : ComponentBase
    {
        [Parameter]
        public string Id { get; set; } = string.Empty;
        public List<ImportHeaderPI> FileResult = new List<ImportHeaderPI>();
        public List<ImportHeaderPI> TmpFileResult = new List<ImportHeaderPI>();
        public List<ImportTracking> StatusResult = new List<ImportTracking>();

        public List<ImportHeader> FileResultHeader = new List<ImportHeader>();
        public bool showModal = false;
        private bool isModalVisible = false;
        private string incidentAccidentFilterType { get; set; } = string.Empty;
        private string incidentAccidentFilterValue { get; set; } = string.Empty;
        private bool incidentAccidentFilterActive = false;
        bool isDivVisible = false;
        int deleteId;
        public string? alertMessage;
        private string Remark = string.Empty;
        private bool isLoading = false;

        IJSObjectReference _jsModule;

        private List<fundReturnFilterValue> advanceFilter = new();
        private bool isAdvancedFilterActive { get; set; } = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();



        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        public class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/PurchaseImportPages/SummaryPI.razor.js");
            fuelStockPageActive = 1;
            if (Id == string.Empty || Id == null)
            {
                var restRow = await PurchaseImportServices.GetImportPITotalRow("0", loginService.activeUser.token, "|*|");
                fuelStockNumberofPages = restRow.Data;
                await LoadData("|*|");
            }
            else
            {
                var restRow = await PurchaseImportServices.GetImportPITotalRow(Id, loginService.activeUser.token, "|*|");
                fuelStockNumberofPages = restRow.Data;
                await LoadData("|*|");
            }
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/SummaryPI")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/SummaryPI")).moduleId);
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
            TmpFileResult.Clear();

            if (Id == string.Empty || Id == null)
            {
                var data = await PurchaseImportServices.GetImportPIHeader("0", loginService.activeUser.token, fuelStockPageActive.ToString(), Filter);
                if (data.Data != null)
                {
                    foreach (var item in data.Data)
                    {
                        if (item != null)
                        {
                            FileResult.Add(item);
                            TmpFileResult.Add(item);
                        }
                    }
                }

                if (TmpFileResult.Count() != 0)
                {
                    foreach (var dataTmp in TmpFileResult)
                    {
                        if (dataTmp.Status == 1)
                        {
                            var dataHeader = await PurchaseImportServices.GetImportDetailByIdCode(dataTmp.IdCode, loginService.activeUser.token);
                            if (dataHeader != null)
                            {
                                int checkData = dataHeader.Data.ImportHeaders.Status;
                                if (checkData == 2 || checkData == 8 || checkData == 12)
                                {
                                    FileResultHeader.Add(dataHeader.Data.ImportHeaders);
                                }
                            }
                        }
                    }
                }

                //var dataHeader = await PurchaseImportServices.GetImportHeader("2,8,12", loginService.activeUser.token, "1", "");
                //if (dataHeader.Data != null)
                //{
                //    foreach (var TmpHeader in dataHeader.Data)
                //    {
                //        foreach (var TmpPI in FileResult)
                //        {
                //            if (TmpPI.Status == 1)
                //            {
                //                if (TmpPI.IdImportHeader == TmpHeader.Id)
                //                {
                //                    FileResultHeader.Add(TmpHeader);
                //                }
                //            }
                //        }
                //    }
                //}
                isDivVisible = false;
            }
            else
            {
                var data = await PurchaseImportServices.GetImportPIHeader(Id, loginService.activeUser.token, fuelStockPageActive.ToString(), Filter);
                if (data.Data != null)
                {
                    foreach (var item in data.Data)
                    {
                        if (item != null)
                        {
                            FileResult.Add(item);
                            TmpFileResult.Add(item);
                        }
                    }
                }

                //var dataHeader = await PurchaseImportServices.GetImportHeader("2,8,12", loginService.activeUser.token, "1", "");
                //if (dataHeader.Data != null)
                //{
                //    foreach (var TmpHeader in dataHeader.Data)
                //    {
                //        foreach (var TmpPI in FileResult)
                //        {
                //            if (TmpPI.Status == 1)
                //            {
                //                if (TmpPI.IdImportHeader == TmpHeader.Id)
                //                {
                //                    FileResultHeader.Add(TmpHeader);
                //                }
                //            }
                //        }
                //    }
                //}

                if (TmpFileResult.Count() != 0)
                {
                    foreach (var dataTmp in TmpFileResult)
                    {
                        if (dataTmp.Status == 1)
                        {
                            var dataHeader = await PurchaseImportServices.GetImportDetailByIdCode(dataTmp.IdCode, loginService.activeUser.token);
                            if (dataHeader != null)
                            {
                                int checkData = dataHeader.Data.ImportHeaders.Status;
                                if (checkData == 2 || checkData == 8 || checkData == 12)
                                {
                                    FileResultHeader.Add(dataHeader.Data.ImportHeaders);
                                }
                            }
                        }
                    }
                }

                isDivVisible = true;
            }
            incidentAccidentFilterType = "";
            StateHasChanged();

        }


        private void GetDetail(string id)
        {
            navigate.NavigateTo($"/DetailPI/{id}");
        }

        private async void Clear()
        {
            navigate.NavigateTo($"/SummaryPI");
            Id = string.Empty;
            await LoadData("|*|");
        }

        private void HideModal()
        {
            showModal = false;
        }

        private async void incidentAccidentFilter()
        {
            if (incidentAccidentFilterType.Length > 0)
            {
                incidentAccidentFilterActive = true;

                if (incidentAccidentFilterType.Equals("Vendor"))
                {
                    var data = FileResult.Where(item => item.VendorName.Contains(incidentAccidentFilterValue, StringComparison.OrdinalIgnoreCase)).ToList();
                    TmpFileResult.Clear();
                    TmpFileResult.AddRange(data);
                }
                else if (incidentAccidentFilterType.Equals("LOC"))
                {

                }
                else if (incidentAccidentFilterType.Equals("STATUS"))
                {

                }

                StateHasChanged();
            }
            else
            {
                //await _jsModule.InvokeVoidAsync("showAlert", "Please Select Filter Type !");
            }
        }

        private async void resetIncidentAccidentFilter()
        {
            TmpFileResult.Clear();
            FileResult.ForEach(item => { TmpFileResult.Add(item); });
            StateHasChanged();
        }

        private async void GetImportTrackingPI(string id)
        {
            StatusResult.Clear();
            var data = await PurchaseImportServices.GetImportTrackingPI(id, loginService.activeUser.token);
            foreach (var item in data.Data)
            {
                if (item != null)
                {
                    StatusResult.Add(item);
                }
            }
            StateHasChanged();
        }

        private async Task GoBack()
        {
            await JSRuntime.InvokeVoidAsync("history.go", -1);
        }

        private async Task HandleUserChoiceAsync(bool choice, string remark)
        {
            if (choice == true)
            {
                await RejectAction(deleteId, remark);
            }

            isModalVisible = false;

            await LoadData("|*|");
            StateHasChanged();

        }

        private void RejectHeaderAsync(int id)
        {
            isModalVisible = true;
            deleteId = id;
            Remark = string.Empty;
            StateHasChanged();

        }

        private async Task RejectAction(int id, string remark)
        {
            isLoading = true;
            QueryModel<ImportHeaderPI> HeaderData = new QueryModel<ImportHeaderPI>();
            HeaderData.Data = new ImportHeaderPI();
            try
            {
                HeaderData.Data.Id = id;
                HeaderData.Data.Status = 5;
                HeaderData.Data.Remark = remark;
                HeaderData.userEmail = loginService.activeUser.userName;
                HeaderData.userAction = "U";
                HeaderData.userActionDate = DateTime.Now;
                var result = await PurchaseImportServices.EditImportHeaderStatusPI(HeaderData, loginService.activeUser.token);
                if (result.isSuccess == true)
                {
                    navigate.NavigateTo("/OutstandingMerchandise");

                }
                else
                {
                    alertMessage = result.ErrorMessage.ToString();
                }
            }
            catch (Exception ex) 
            {
                alertMessage = ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async void DownloadFile(string id)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                var data = await PurchaseImportServices.GetImportFilePIById(id, loginService.activeUser.token);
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

        private bool CheckHeaderStatus(int idHeader)
        {
            var data = FileResultHeader.Any(id => id.Id == idHeader);
            return data;
        }

        private async Task ExportPO(string PINumber, int id)
        {
            isLoading = true;
            try
            {
                var data = await PurchaseImportServices.GetImportUploadPO(id.ToString(), loginService.activeUser.token);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = PINumber + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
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
                    else if (fil.type.Equals("InvoiceNumber"))
                    {
                        compileCond += $"ipih.InvoiceNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
                        else if (fil.type.Equals("InvoiceNumber"))
                        {
                            compileCond += $"ipih.InvoiceNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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

                    if (Id == string.Empty || Id == null)
                    {
                        var frpz = await PurchaseImportServices.GetImportPITotalRow("0", loginService.activeUser.token, compileCond);
                        fuelStockNumberofPages = frpz.Data;
                    }
                    else
                    {
                        var frpz = await PurchaseImportServices.GetImportPITotalRow(Id, loginService.activeUser.token, compileCond);
                        fuelStockNumberofPages = frpz.Data;
                    }
                       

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

                if (Id == string.Empty || Id == null)
                {
                    var restRow = await PurchaseImportServices.GetImportPITotalRow("0", loginService.activeUser.token, "|*|");
                    fuelStockNumberofPages = restRow.Data;
                }
                else
                {
                    var restRow = await PurchaseImportServices.GetImportPITotalRow(Id, loginService.activeUser.token, "|*|");
                    fuelStockNumberofPages = restRow.Data;
                }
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

    //public class fundReturnFilterValue
    //{
    //    public string type { get; set; } = string.Empty;
    //    public string value { get; set; } = string.Empty;
    //}
}

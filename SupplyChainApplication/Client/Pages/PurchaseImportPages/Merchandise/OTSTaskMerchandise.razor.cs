using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.DbModel;
using Microsoft.JSInterop;
using System.Net.Http;
using System.IO;
using System.ComponentModel;
using System.Reflection.Metadata;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.IO.Pipelines;
using SupplyChainApplication.Client.Pages.PurchaseImportPages.InventoryControl;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.MainModel.Login;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise
{
    public partial class OTSTaskMerchandise : ComponentBase
    {
        public List<ImportDataPI> FileResultPI = new List<ImportDataPI>();
        public List<ImportDataPO> FileResultPO = new List<ImportDataPO>();
        public List<ImportHeader> FileResult = new List<ImportHeader>();
        public List<ImportTracking> StatusResult = new List<ImportTracking>();
        public List<ImportData> ImportDetailResultPI = new List<ImportData>();
        public string? alertMessage;
        public bool showModal = false;

        
        List<int> IdTmp = new List<int>();
        List<int> IdTmpPO = new List<int>();
        private List<fundReturnFilterValue> advanceFilter = new();
        private bool isAdvancedFilterActive { get; set; } = false;

        private List<int> selectedItems = new List<int>();

        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;
        private bool userChoice;
        public bool ststusRecon = true;

        private string Remark = string.Empty;
        private bool isLoading = false;


        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;

        IJSObjectReference _jsModule;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/PurchaseImportPages/Merchandise/OTSTaskMerchandise.razor.js");
            fuelStockPageActive = 1;
            var restRow = await PurchaseImportServices.GetImportTotalRow("2,8,12", loginService.activeUser.token, "|*|");
            fuelStockNumberofPages = restRow.Data;
            await LoadData("|*|");
            reconsiledPI();
            reconsiledPO();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/OutstandingMerchandise")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/OutstandingMerchandise")).moduleId);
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

        private async Task SummaryPI(string id)
        {
            navigate.NavigateTo($"/SummaryPI/{id}");
        }

        private async Task SummaryPO(string id)
        {
            navigate.NavigateTo($"/SummaryPO/{id}");
        }

        private async Task LoadData(string filter)
        {
            FileResult.Clear();
            FileResultPI.Clear();
            selectedItems.Clear();

            var data = await PurchaseImportServices.GetImportHeader("2,8,12", loginService.activeUser.token, fuelStockPageActive.ToString(), filter);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }

            foreach (var dataId in FileResult)
            {
                var dataPI = await PurchaseImportServices.GetImportPIHeaderStatus(dataId.Id.ToString(), loginService.activeUser.token);
                if (dataPI.Data != null)
                {
                    foreach (var item in dataPI.Data)
                    {
                        if (item != null)
                        {
                            if (item.Status == 1)
                            {
                                var GetItem = await PurchaseImportServices.GetImportPIDetail(item.Id.ToString(), loginService.activeUser.token);
                                if (GetItem.Data != null)
                                {
                                    FileResultPI.Add(GetItem.Data);
                                }
                            }
                        }
                    }
                }

                var dataPO = await PurchaseImportServices.GetImportPOHeaderStatus(dataId.Id.ToString(), loginService.activeUser.token);
                if (dataPO.Data != null)
                {
                    foreach (var item in dataPO.Data)
                    {
                        if (item != null)
                        {
                            if (item.Status == 1)
                            {
                                var GetItem = await PurchaseImportServices.GetImportPODetail(item.Id.ToString(), loginService.activeUser.token);
                                if (GetItem.Data != null)
                                {
                                    //var checkPI = FileResultPI.Where(id => id.ImportHeadersPI.Id == GetItem.Data.ImportHeadersPO.IdImportPIHeader).FirstOrDefault();
                                    //if (checkPI != null) 
                                    //{
                                        FileResultPO.Add(GetItem.Data);
                                    //}
                                }
                            }
                        }
                    }
                }


                var detailImport = await PurchaseImportServices.GetImportDetail(dataId.Id.ToString(), loginService.activeUser.token);
                if (detailImport.Data != null)
                {
                    ImportDetailResultPI.Add(detailImport.Data);
                }
            }
            StateHasChanged();
        }

        private async Task QuotationCeramic()
        {
            isLoading = true;
            alertMessage = null;
            if (selectedItems.Count != 0)
            {
                foreach (var idItem in selectedItems)
                {
                    var data = await PurchaseImportServices.QuotationCeramic(idItem.ToString(), loginService.activeUser.token);
                    if (data.Data != null)
                    {
                        var contentType = new MemoryStream(data.Data);
                        using var streamRef = new DotNetStreamReference(stream: contentType);
                        string filename = DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                        await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                    }
                    else
                    {
                        alertMessage = data.ErrorMessage.ToString() ;
                    }
                }
            }
            else
            {
                alertMessage = "Please select the checkbox button first before proceeding..!";
            }
            isLoading = false;
        }

        private async Task QuotationNonCeramic()
        {
            isLoading = true;
            alertMessage = null;
            if (selectedItems.Count != 0)
            {
                foreach (var idItem in selectedItems)
                {
                    var data = await PurchaseImportServices.QuotationNonCeramic(idItem.ToString(), loginService.activeUser.token);
                    if (data.Data != null)
                    {
                        var contentType = new MemoryStream(data.Data);
                        using var streamRef = new DotNetStreamReference(stream: contentType);
                        string filename = DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                        await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                    }
                    else
                    {
                        alertMessage = data.ErrorMessage.ToString();
                    }
                }
            }
            else
            {
                alertMessage = "Please select the checkbox button first before proceeding..!";
            }
            isLoading = false;
        }

        private void ApproveHeaderAsync()
        {
            if (selectedItems.Any())
            {
                foreach (var IdHeader in selectedItems)
                {
                    var CheckHeaderPI = FileResultPI.FirstOrDefault(data => data.ImportHeadersPI.IdImportHeader == IdHeader);
                    var CheckHeaderPO = FileResultPO.FirstOrDefault(data => data.ImportHeadersPO.IdImportHeader == IdHeader);

                    if (CheckHeaderPI != null && CheckHeaderPO != null)
                    {
                        var CheckHeaderData = IdTmp.FirstOrDefault(data => data == IdHeader);
                        var chaeckHeaderDataPO = IdTmpPO.FirstOrDefault(data => data == IdHeader);

                        if (CheckHeaderData == 0 && chaeckHeaderDataPO == 0)
                        {
                            isConfirmButtonClicked = true;
                            isModalVisible = true;
                            Remark = string.Empty;
                        }
                        else
                        {
                            alertMessage = "PI or PO are not fully matched..!";
                        }                       
                    }
                    else
                    {
                        alertMessage = "PI or PO are not fully matched..!";
                    }
                }
            }
            else
            {
                alertMessage = "Please select the checkbox button first before proceeding..!";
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
                alertMessage = "Please select the checkbox button first before proceeding..!";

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

            reconsiledPI();
            reconsiledPO();
            StateHasChanged();

        }

        private async Task ConfirmAction(string remark)
        {
            isLoading = true;
            alertMessage = null;
            foreach (var idItem in selectedItems)
            {
                QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                HeaderData.Data = new ImportHeader();

                HeaderData.Data.Id = idItem;
                HeaderData.Data.Status = 4;
                HeaderData.Data.Remark = remark;
                HeaderData.userEmail = loginService.activeUser.userName;
                HeaderData.userAction = "U";
                HeaderData.userActionDate = DateTime.Now;
                var result = await PurchaseImportServices.EditImportHeaderStatus(HeaderData, loginService.activeUser.token);
                if (result.isSuccess == true)
                {
                    //navigate.NavigateTo("/OutstandingMerchandise");
                    var restRow = await PurchaseImportServices.GetImportTotalRow("2,8,12", loginService.activeUser.token, "|*|");
                    fuelStockNumberofPages = restRow.Data;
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
            alertMessage = null;
            foreach (var idItem in selectedItems)
            {
                QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                HeaderData.Data = new ImportHeader();

                HeaderData.Data.Id = idItem;
                HeaderData.Data.Status = 5;
                HeaderData.Data.Remark = remark;
                HeaderData.userEmail = loginService.activeUser.userName;
                HeaderData.userAction = "U";
                HeaderData.userActionDate = DateTime.Now;
                var result = await PurchaseImportServices.EditImportHeaderStatus(HeaderData, loginService.activeUser.token);
                if (result.isSuccess == true)
                {
                    navigate.NavigateTo("/OutstandingMerchandise");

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

        private void reconsiledPI()
        {
            foreach (var DataDetailPI in FileResultPI)
            {
                List<ImportDataPI> DataReconsiled = new List<ImportDataPI>();

                foreach (var dataPI in DataDetailPI.ImportDetailPI)
                {
                    var compareHeader = ImportDetailResultPI.FirstOrDefault(data => data.ImportHeaders.Id == DataDetailPI.ImportHeadersPI.IdImportHeader);
                    if (compareHeader != null && dataPI.IdItem != "SAMPLE")
                    {
                        ImportDataPI datatmp = new ImportDataPI();
                        ImportDetailPI tmpDetailPI = new ImportDetailPI();

                        var matchingItem = compareHeader.ImportDetail.FirstOrDefault(item2 => item2.IdItem == dataPI.IdItem && item2.ItemName.Replace(" ", "") == dataPI.ItemName.Replace(" ", ""));

                        if (matchingItem != null)
                        {
                            tmpDetailPI.IdItem = dataPI.IdItem;
                            tmpDetailPI.ItemName = dataPI.ItemName;

                            if (matchingItem.QtyRevise == 0)
                            {
                                tmpDetailPI.Qty = dataPI.Qty;
                                tmpDetailPI.QtyIC = matchingItem.QtyPO;
                            }
                            else if (matchingItem.QtyRevise != 0 && compareHeader.ImportHeaders.Status == 6)
                            {
                                tmpDetailPI.Qty = dataPI.Qty;
                                tmpDetailPI.QtyIC = matchingItem.QtyPO;
                            }
                            else if (matchingItem.QtyRevise != 0 && compareHeader.ImportHeaders.Status == 12)
                            {
                                tmpDetailPI.Qty = dataPI.Qty;
                                tmpDetailPI.QtyIC = matchingItem.QtyRevise;
                            }                          
                        }
                        else
                        {
                            tmpDetailPI.IdItem = dataPI.IdItem;
                            tmpDetailPI.ItemName = dataPI.ItemName;
                            tmpDetailPI.Qty = dataPI.Qty;
                        }

                        datatmp.ImportDetailPI.Add(tmpDetailPI);
                        datatmp.ImportHeadersPI.Id = DataDetailPI.ImportHeadersPI.IdImportHeader;
                        DataReconsiled.Add(datatmp);
                    }
                }


                foreach (var dataDetail in ImportDetailResultPI)
                {
                    foreach (var Detail in dataDetail.ImportDetail)
                    {
                        if (Detail.IdItem != "SAMPLE")
                        {
                            ImportDataPI datatmp = new ImportDataPI();
                            ImportDetailPI tmpDetailPI = new ImportDetailPI();

                            var compareData = FileResultPI.FirstOrDefault(data => data.ImportHeadersPI.IdImportHeader == DataDetailPI.ImportHeadersPI.IdImportHeader);
                            if (compareData != null)
                            {
                                if (compareData.ImportHeadersPI.IdImportHeader == dataDetail.ImportHeaders.Id)
                                {
                                    var matchingItem = compareData.ImportDetailPI.FirstOrDefault(item2 => item2.IdItem == Detail.IdItem && item2.ItemName.Replace(" ", "") == Detail.ItemName.Replace(" ", ""));
                                    if (matchingItem == null)
                                    {
                                        tmpDetailPI.IdItem = Detail.IdItem;
                                        tmpDetailPI.ItemName = Detail.ItemName;
                                        tmpDetailPI.QtyIC = Detail.QtyPO;

                                        datatmp.ImportDetailPI.Add(tmpDetailPI);
                                        datatmp.ImportHeadersPI.IdImportHeader = DataDetailPI.ImportHeadersPI.IdImportHeader;
                                        DataReconsiled.Add(datatmp);
                                    }
                                }
                            }
                        }
                    }
                }

                foreach (var checkdata in DataReconsiled)
                {
                    var compareData = checkdata.ImportDetailPI.FirstOrDefault(data => data.Qty == data.QtyIC);
                    if (compareData == null)
                    {
                        if (checkdata.ImportHeadersPI.IdImportHeader == 0)
                        {
                            IdTmp.Add(checkdata.ImportHeadersPI.Id);
                        }
                        else
                        {
                            IdTmp.Add(checkdata.ImportHeadersPI.IdImportHeader);
                        }
                    }
                }
                DataReconsiled.Clear();
            }
        }

        private void reconsiledPO()
        {
            foreach (var DataDetailPO in FileResultPO)
            {
                List<ImportDataPO> DataReconsiled = new List<ImportDataPO>();

                foreach (var dataPO in DataDetailPO.ImportDetailPO)
                {
                    var compareHeader = FileResultPI.FirstOrDefault(data => data.ImportHeadersPI.Id == DataDetailPO.ImportHeadersPO.IdImportPIHeader);
                    if (compareHeader != null )
                    {
                        ImportDataPO datatmp = new ImportDataPO();
                        ImportDetailPO tmpDetailPO = new ImportDetailPO();

                        var matchingItem = compareHeader.ImportDetailPI.FirstOrDefault(item2 => item2.IdItem == dataPO.IdItem && item2.ItemName.Replace(" ", "") == dataPO.ItemName.Replace(" ", ""));
                      
                        if (matchingItem != null)
                        {
                            if (matchingItem.IdItem != "SAMPLE")
                            {
                                tmpDetailPO.IdItem = dataPO.IdItem;
                                tmpDetailPO.ItemName = dataPO.ItemName;
                                tmpDetailPO.Qty = dataPO.Qty;
                                tmpDetailPO.QtyPI = matchingItem.Qty;
                            }
                        }
                        else
                        {
                            tmpDetailPO.IdItem = dataPO.IdItem;
                            tmpDetailPO.ItemName = dataPO.ItemName;
                            tmpDetailPO.Qty = dataPO.Qty;
                        }

                        datatmp.ImportDetailPO.Add(tmpDetailPO);
                        datatmp.ImportHeadersPO.Id = DataDetailPO.ImportHeadersPO.IdImportHeader;
                        DataReconsiled.Add(datatmp);

                    }
                }


                foreach (var dataDetail in FileResultPI)
                {
                    foreach (var Detail in dataDetail.ImportDetailPI)
                    {
                        ImportDataPO datatmp = new ImportDataPO();
                        ImportDetailPO tmpDetailPO = new ImportDetailPO();

                        if (Detail.IdItem != "SAMPLE")
                        {
                            var compareData = FileResultPO.FirstOrDefault(data => data.ImportHeadersPO.IdImportHeader == DataDetailPO.ImportHeadersPO.IdImportHeader);
                            if (compareData != null)
                            {
                                if (compareData.ImportHeadersPO.IdImportHeader == dataDetail.ImportHeadersPI.IdImportHeader)
                                {
                                    var matchingItem = compareData.ImportDetailPO.FirstOrDefault(item2 => item2.IdItem == Detail.IdItem && item2.ItemName.Replace(" ", "") == Detail.ItemName.Replace(" ", ""));
                                    if (matchingItem == null)
                                    {
                                        tmpDetailPO.IdItem = Detail.IdItem;
                                        tmpDetailPO.ItemName = Detail.ItemName;
                                        tmpDetailPO.QtyPI = Detail.Qty;

                                        datatmp.ImportDetailPO.Add(tmpDetailPO);
                                        datatmp.ImportHeadersPO.IdImportHeader = DataDetailPO.ImportHeadersPO.IdImportHeader;
                                        DataReconsiled.Add(datatmp);
                                    }
                                }
                            }
                        }

      
                    }
                }

                foreach (var checkdata in DataReconsiled)
                {
                    var compareData = checkdata.ImportDetailPO.FirstOrDefault(data => data.Qty == data.QtyPI);
                    if (compareData == null)
                    {
                        if (checkdata.ImportHeadersPO.IdImportHeader == 0)
                        {
                            IdTmpPO.Add(checkdata.ImportHeadersPO.Id);
                        }
                        else
                        {
                            IdTmpPO.Add(checkdata.ImportHeadersPO.IdImportHeader);
                        }
                    }
                }

                DataReconsiled.Clear();
            }
        }

        private int checkRecoidPI(int IdImportHeader)
        {
            int result = 0;
           
            var CheckHeader = FileResultPI.FirstOrDefault(data => data.ImportHeadersPI.IdImportHeader == IdImportHeader);
            if (CheckHeader != null)
            {
                foreach (var data in IdTmp)
                {
                    if (data == IdImportHeader)
                    {
                        result = 2;
                    }
                }
            }
            else
            {
                result = 1;
            }
  
            return result;
        }

        private int checkRecoidPO(int IdImportHeader)
        {
            int result = 0;
      
            var CheckHeader = FileResultPO.FirstOrDefault(data => data.ImportHeadersPO.IdImportHeader == IdImportHeader);
            if (CheckHeader != null)
            {
                var CheckHeaderPI = FileResultPI.FirstOrDefault(data => data.ImportHeadersPI.IdImportHeader == IdImportHeader);
                if (CheckHeaderPI != null)
                {
                    if (CheckHeader.ImportHeadersPO.IdImportPIHeader == CheckHeaderPI.ImportHeadersPI.Id)
                    {
                        foreach (var data in IdTmpPO)
                        {
                            if (data == IdImportHeader)
                            {
                                result = 2;
                            }
                        }
                    }
                    else
                    {
                        result = 2;
                    }
                }
                else
                {
                    result = 2;
                }
            }         
            else
            {
                result = 1;
            }
           
            return result;
        }

        private async void DownloadFile(string id)
        {
            alertMessage = null;
            isLoading = true;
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

            reconsiledPI();
            reconsiledPO();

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

                    await LoadData(compileCond);

                    var frpz = await PurchaseImportServices.GetImportTotalRow("2,8,12", loginService.activeUser.token, compileCond);
                    fuelStockNumberofPages = frpz.Data;

                    reconsiledPI();
                    reconsiledPO();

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

                var restRow = await PurchaseImportServices.GetImportTotalRow("2,8,12", loginService.activeUser.token, "|*|");
                fuelStockNumberofPages = restRow.Data;
                await LoadData("|*|");
                reconsiledPI();
                reconsiledPO();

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

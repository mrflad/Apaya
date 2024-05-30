using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.DbModel;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Import
{
    public partial class OTSTaskImport : ComponentBase
    {
        public List<ImportHeaderPI> FileResultPI = new List<ImportHeaderPI>();
        public List<ImportHeaderPO> FileResultPO = new List<ImportHeaderPO>();
        public List<ImportHeader> FileResult = new List<ImportHeader>();
        public List<ImportTracking> StatusResult = new List<ImportTracking>();
        //public List<ImportData> ImportDetailResultPI = new List<ImportData>();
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
        private bool isUnApproveDisabled = false;
        private bool isRejectDisabled = false;
        private bool isSubmitFinance = false;
        private bool isPayment= false;

        private int IdHeader;
        private string IdCode = string.Empty;
        private string SiteName = string.Empty;
        private string CategoryName = string.Empty;
        private string VendorName = string.Empty;
        private DateTime SubmitFinanceDate = DateTime.MinValue;
        private DateTime Payment = DateTime.MinValue;
        private DateTime? ETD = null;
        private DateTime? ETA = null;
        private string Remark = string.Empty;
        private string Note = string.Empty;
        private bool isLoading = false;

        private List<fundReturnFilterValue> advanceFilter = new();
        private bool isAdvancedFilterActive { get; set; } = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();


        IJSObjectReference _jsModule;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/PurchaseImportPages/Import/OTSTaskImport.razor.js");
            fuelStockPageActive = 1;
            var restRow = await PurchaseImportServices.GetImportTotalRow("4,7,9,14", loginService.activeUser.token, "|*|");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/OutstandingImport")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/OutstandingImport")).moduleId);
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
        private async Task LoadData(string filter)
        {
            FileResult.Clear();
            FileResultPI.Clear();
            FileResultPO.Clear();
            selectedItems.Clear();

            var data = await PurchaseImportServices.GetImportHeader("4,7,9,14", loginService.activeUser.token, fuelStockPageActive.ToString(), filter);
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
                                FileResultPI.Add(item);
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
                                FileResultPO.Add(item);
                            }
                        }
                    }
                }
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

        private async Task SummaryPI(string id)
        {
            navigate.NavigateTo($"/SummaryPI/{id}");
        }

        private async Task SummaryPO(string id)
        {
            navigate.NavigateTo($"/SummaryPO/{id}");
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

        private void RejectHeaderAsync()
        {
            if (selectedItems.Any())
            {
                isConfirmButtonClicked = 2;
                isModalVisible = true;
                Remark = string.Empty;
            }
            else
            {
                alertMessage = "Please select the checkbox button first before proceeding..!";

            }
            StateHasChanged();

        }

        private void UnApproveHeaderAsync()
        {
            if (selectedItems.Any())
            {
                isConfirmButtonClicked = 3;
                isModalVisible = true;
                Remark = string.Empty;
            }
            else
            {
                alertMessage = "Please select the checkbox button first.!";
            }
            StateHasChanged();
        }

        private void SubmitFinanceHeaderAsync()
        {
            if (selectedItems.Any())
            {
                isConfirmButtonClicked = 4;
                isModalVisible = true;
                Remark = string.Empty;
            }
            else
            {
                alertMessage = "Please select the checkbox button first.!";
            }
            StateHasChanged();
        }

        private void PaymentHeaderAsync()
        {
            if (selectedItems.Any())
            {
                isConfirmButtonClicked = 5;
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

                if (dataHeader.Status == 7 || dataHeader.Status == 14)
                {
                    if (dataHeader.SumbitFinanceDate != DateTime.MinValue && dataHeader.Payment != DateTime.MinValue )
                    {
                        isApproveDisabled = true;
                        isRejectDisabled = true;
                        isUnApproveDisabled = false;
                        isSubmitFinance = true;
                        isPayment = true;
                    }
                    else if (dataHeader.SumbitFinanceDate != DateTime.MinValue && dataHeader.Payment == DateTime.MinValue)
                    {
                        isApproveDisabled = true;
                        isRejectDisabled = true;
                        isUnApproveDisabled = false;
                        isSubmitFinance = true;
                        isPayment = false;
                    }
                    else if (dataHeader.SumbitFinanceDate == DateTime.MinValue && dataHeader.Payment != DateTime.MinValue)
                    {
                        isApproveDisabled = true;
                        isRejectDisabled = true;
                        isUnApproveDisabled = false;
                        isSubmitFinance = true;
                        isPayment = true;
                    }
                    else
                    {

                        isApproveDisabled = true;
                        isRejectDisabled = true;
                        isUnApproveDisabled = false;
                        isSubmitFinance = false;
                        isPayment = false;
                    }
                }
                else
                { 
                    isUnApproveDisabled = true;
                    isSubmitFinance = true;
                    isPayment = true;
                    isRejectDisabled = false;
                    isApproveDisabled = false;
                }

            }
            else if (isChecked == "False" && dataHeader.Id != 0)
            {
                selectedItems.Remove(dataHeader.Id);
                alertMessage = null;

                isUnApproveDisabled = false;
                isRejectDisabled = false;
                isApproveDisabled = false;
                isSubmitFinance = false;
                isPayment = false;
            }
            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice, string Remark)
        {
            alertMessageRemark = "";
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == 1)
            {
                remarkReject = false;
                isModalVisible = false;
                await ConfirmAction(Remark);
                await LoadData("|*|");
            }

            if (userChoice == true && isConfirmButtonClicked == 2 && Remark.Replace(" ", "") != "")
            {
                remarkReject = false;
                isModalVisible = false;
                await RejectAction(Remark);
                await LoadData("|*|");
            }
            else if (userChoice == true && isConfirmButtonClicked == 2 && Remark.Replace(" ", "") == "")
            {
                isModalVisible = true;
                remarkReject = true;
                alertMessageRemark = "Remark Mandatory..!!";
            }

            if (userChoice == true && isConfirmButtonClicked == 3)
            {
                remarkReject = false;
                isModalVisible = false;
                await UnApproveAction(Remark);
                await LoadData("|*|");
            }

            if (userChoice == true && isConfirmButtonClicked == 4)
            {
                remarkReject = false;
                isModalVisible = false;
                await SubmitFinanceAction();
                await LoadData("|*|");
            }

            if (userChoice == true && isConfirmButtonClicked == 5)
            {
                remarkReject = false;
                isModalVisible = false;
                await PaymentAction();
                await LoadData("|*|");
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
            try
            {
                foreach (var idItem in selectedItems)
                {
                    QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                    HeaderData.Data = new ImportHeader();

                    HeaderData.Data.Id = idItem;
                    HeaderData.Data.Status = 7;
                    HeaderData.Data.Remark = remark;
                    HeaderData.userEmail = loginService.activeUser.userName;
                    HeaderData.userAction = "U";
                    HeaderData.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.EditImportHeaderStatus(HeaderData, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        var restRow = await PurchaseImportServices.GetImportTotalRow("4,7,9,14", loginService.activeUser.token, "|*|");
                        fuelStockNumberofPages = restRow.Data;
                    }
                    else
                    {
                        alertMessage = result.ErrorMessage.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            isLoading = false;

            StateHasChanged();
        }

        private async Task UnApproveAction(string remark)
        {
            isLoading = true;
            try
            {
                foreach (var idItem in selectedItems)
                {
                    QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                    HeaderData.Data = new ImportHeader();

                    HeaderData.Data.Id = idItem;
                    HeaderData.Data.Status = 9;
                    HeaderData.Data.Remark = remark;
                    HeaderData.userEmail = loginService.activeUser.userName;
                    HeaderData.userAction = "U";
                    HeaderData.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.EditImportHeaderStatus(HeaderData, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        var restRow = await PurchaseImportServices.GetImportTotalRow("4,7,9,14", loginService.activeUser.token, "|*|");
                        fuelStockNumberofPages = restRow.Data;
                    }
                    else
                    {
                        alertMessage = result.ErrorMessage.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task RejectAction(string remark)
        {
            isLoading = true;
            try
            {
                foreach (var idItem in selectedItems)
                {
                    QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                    HeaderData.Data = new ImportHeader();

                    HeaderData.Data.Id = idItem;
                    HeaderData.Data.Status = 8;
                    HeaderData.Data.Remark = remark;
                    HeaderData.userEmail = loginService.activeUser.userName;
                    HeaderData.userAction = "U";
                    HeaderData.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.EditImportHeaderStatus(HeaderData, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        var restRow = await PurchaseImportServices.GetImportTotalRow("4,7,9,14", loginService.activeUser.token, "|*|");
                        fuelStockNumberofPages = restRow.Data;

                    }
                    else
                    { 
                        alertMessage = result.ErrorMessage.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            isLoading = false;
           
            StateHasChanged();
        }

        private async Task SubmitFinanceAction()
        {
            isLoading = true;
            try 
            {
                foreach (var idItem in selectedItems)
                {
                    QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                    HeaderData.Data = new ImportHeader();

                    HeaderData.Data.Id = idItem;
                    HeaderData.userEmail = loginService.activeUser.userName;
                    HeaderData.userAction = "U";
                    HeaderData.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.EditImportHeaderFinanceDate(HeaderData, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        var restRow = await PurchaseImportServices.GetImportTotalRow("4,7,9,14", loginService.activeUser.token, "|*|");
                        fuelStockNumberofPages = restRow.Data;

                    }
                    else
                    { 
                        alertMessage = result.ErrorMessage.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task PaymentAction()
        {
            isLoading = true;
            try
            {
                foreach (var idItem in selectedItems)
                {
                    QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                    HeaderData.Data = new ImportHeader();

                    HeaderData.Data.Id = idItem;
                    HeaderData.userEmail = loginService.activeUser.userName;
                    HeaderData.userAction = "U";
                    HeaderData.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.EditImportHeaderPayment(HeaderData, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        var restRow = await PurchaseImportServices.GetImportTotalRow("4,7,9,14", loginService.activeUser.token, "|*|");
                        fuelStockNumberofPages = restRow.Data;

                    }
                    else
                    { 
                        alertMessage = result.ErrorMessage.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            isLoading = false;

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

        private void reconsiledPI()
        {
            //foreach (var DataDetailPI in FileResultPI)
            //{
            //    List<ImportDataPI> DataReconsiled = new List<ImportDataPI>();

            //    foreach (var dataPI in DataDetailPI.ImportDetailPI)
            //    {
            //        var compareHeader = ImportDetailResultPI.FirstOrDefault(data => data.ImportHeaders.Id == DataDetailPI.ImportHeadersPI.IdImportHeader);
            //        if (compareHeader != null)
            //        {
            //            ImportDataPI datatmp = new ImportDataPI();
            //            ImportDetailPI tmpDetailPI = new ImportDetailPI();

            //            var matchingItem = compareHeader.ImportDetail.FirstOrDefault(item2 => item2.IdItem == dataPI.IdItem);

            //            if (matchingItem != null)
            //            {
            //                tmpDetailPI.IdItem = dataPI.IdItem;
            //                tmpDetailPI.ItemName = dataPI.ItemName;

            //                if (matchingItem.QtyRevise == 0)
            //                {
            //                    tmpDetailPI.Qty = dataPI.Qty;
            //                    tmpDetailPI.QtyIC = matchingItem.QtyPO;
            //                }
            //                else if (matchingItem.QtyRevise != 0 && compareHeader.ImportHeaders.Status == 6)
            //                {
            //                    tmpDetailPI.Qty = dataPI.Qty;
            //                    tmpDetailPI.QtyIC = matchingItem.QtyPO;
            //                }
            //                else if (matchingItem.QtyRevise != 0 && compareHeader.ImportHeaders.Status == 2)
            //                {
            //                    tmpDetailPI.Qty = dataPI.Qty;
            //                    tmpDetailPI.QtyIC = matchingItem.QtyRevise;
            //                }
            //            }
            //            else
            //            {
            //                tmpDetailPI.IdItem = dataPI.IdItem;
            //                tmpDetailPI.ItemName = dataPI.ItemName;
            //                tmpDetailPI.Qty = dataPI.Qty;
            //            }

            //            datatmp.ImportDetailPI.Add(tmpDetailPI);
            //            datatmp.ImportHeadersPI.Id = DataDetailPI.ImportHeadersPI.IdImportHeader;
            //            DataReconsiled.Add(datatmp);
            //        }
            //    }


            //    foreach (var dataDetail in ImportDetailResultPI)
            //    {
            //        foreach (var Detail in dataDetail.ImportDetail)
            //        {
            //            ImportDataPI datatmp = new ImportDataPI();
            //            ImportDetailPI tmpDetailPI = new ImportDetailPI();

            //            var compareData = FileResultPI.FirstOrDefault(data => data.ImportHeadersPI.IdImportHeader == DataDetailPI.ImportHeadersPI.IdImportHeader);
            //            if (compareData != null)
            //            {
            //                if (compareData.ImportHeadersPI.IdImportHeader == dataDetail.ImportHeaders.Id)
            //                {
            //                    var matchingItem = compareData.ImportDetailPI.FirstOrDefault(item2 => item2.IdItem == Detail.IdItem);
            //                    if (matchingItem == null)
            //                    {
            //                        tmpDetailPI.IdItem = Detail.IdItem;
            //                        tmpDetailPI.ItemName = Detail.ItemName;
            //                        tmpDetailPI.QtyIC = Detail.QtyPO;

            //                        datatmp.ImportDetailPI.Add(tmpDetailPI);
            //                        datatmp.ImportHeadersPI.IdImportHeader = DataDetailPI.ImportHeadersPI.IdImportHeader;
            //                        DataReconsiled.Add(datatmp);
            //                    }
            //                }
            //            }
            //        }
            //    }

            //    foreach (var checkdata in DataReconsiled)
            //    {
            //        var compareData = checkdata.ImportDetailPI.FirstOrDefault(data => data.Qty == data.QtyIC);
            //        if (compareData == null)
            //        {
            //            if (checkdata.ImportHeadersPI.IdImportHeader == 0)
            //            {
            //                IdTmp.Add(checkdata.ImportHeadersPI.Id);
            //            }
            //            else
            //            {
            //                IdTmp.Add(checkdata.ImportHeadersPI.IdImportHeader);
            //            }
            //        }
            //    }
            //    DataReconsiled.Clear();
            //}
        }

        private void reconsiledPO()
        {
            //foreach (var DataDetailPO in FileResultPO)
            //{
            //    List<ImportDataPO> DataReconsiled = new List<ImportDataPO>();

            //    foreach (var dataPO in DataDetailPO.ImportDetailPO)
            //    {
            //        var compareHeader = FileResultPI.FirstOrDefault(data => data.ImportHeadersPI.Id == DataDetailPO.ImportHeadersPO.IdImportPIHeader);
            //        if (compareHeader != null)
            //        {
            //            ImportDataPO datatmp = new ImportDataPO();
            //            ImportDetailPO tmpDetailPO = new ImportDetailPO();

            //            var matchingItem = compareHeader.ImportDetailPI.FirstOrDefault(item2 => item2.IdItem == dataPO.IdItem);

            //            if (matchingItem != null)
            //            {
            //                tmpDetailPO.IdItem = dataPO.IdItem;
            //                tmpDetailPO.ItemName = dataPO.ItemName;
            //                tmpDetailPO.QtyOrdered = dataPO.QtyOrdered;
            //                tmpDetailPO.QtyPI = matchingItem.Qty;
            //            }
            //            else
            //            {
            //                tmpDetailPO.IdItem = dataPO.IdItem;
            //                tmpDetailPO.ItemName = dataPO.ItemName;
            //                tmpDetailPO.QtyOrdered = dataPO.QtyOrdered;
            //            }

            //            datatmp.ImportDetailPO.Add(tmpDetailPO);
            //            datatmp.ImportHeadersPO.Id = DataDetailPO.ImportHeadersPO.IdImportHeader;
            //            DataReconsiled.Add(datatmp);
            //        }
            //    }


            //    foreach (var dataDetail in FileResultPI)
            //    {
            //        foreach (var Detail in dataDetail.ImportDetailPI)
            //        {
            //            ImportDataPO datatmp = new ImportDataPO();
            //            ImportDetailPO tmpDetailPO = new ImportDetailPO();

            //            var compareData = FileResultPO.FirstOrDefault(data => data.ImportHeadersPO.IdImportHeader == DataDetailPO.ImportHeadersPO.IdImportHeader);
            //            if (compareData != null)
            //            {
            //                if (compareData.ImportHeadersPO.IdImportHeader == dataDetail.ImportHeadersPI.IdImportHeader)
            //                {
            //                    var matchingItem = compareData.ImportDetailPO.FirstOrDefault(item2 => item2.IdItem == Detail.IdItem);
            //                    if (matchingItem == null)
            //                    {
            //                        tmpDetailPO.IdItem = Detail.IdItem;
            //                        tmpDetailPO.ItemName = Detail.ItemName;
            //                        tmpDetailPO.QtyPI = Detail.Qty;

            //                        datatmp.ImportDetailPO.Add(tmpDetailPO);
            //                        datatmp.ImportHeadersPO.IdImportHeader = DataDetailPO.ImportHeadersPO.IdImportHeader;
            //                        DataReconsiled.Add(datatmp);
            //                    }
            //                }
            //            }
            //        }
            //    }

            //    foreach (var checkdata in DataReconsiled)
            //    {
            //        var compareData = checkdata.ImportDetailPO.FirstOrDefault(data => data.QtyOrdered == data.QtyPI);
            //        if (compareData == null)
            //        {
            //            if (checkdata.ImportHeadersPO.IdImportHeader == 0)
            //            {
            //                IdTmpPO.Add(checkdata.ImportHeadersPO.Id);
            //            }
            //            else
            //            {
            //                IdTmpPO.Add(checkdata.ImportHeadersPO.IdImportHeader);
            //            }
            //        }
            //    }
            //    DataReconsiled.Clear();
            //}
        }

        private bool checkRecoidPI(int IdImportHeader)
        {
            bool result = false;

            //var CheckHeader = FileResultPI.FirstOrDefault(data => data.ImportHeadersPI.IdImportHeader == IdImportHeader);
            //if (CheckHeader != null)
            //{
            //    foreach (var data in IdTmp)
            //    {
            //        if (data == IdImportHeader)
            //        {
            //            result = true;
            //        }
            //    }
            //}
            //else
            //{
            //    result = true;
            //}

            return result;
        }

        private bool checkRecoidPO(int IdImportHeader)
        {
            bool result = false;

            //var CheckHeader = FileResultPO.FirstOrDefault(data => data.ImportHeadersPO.IdImportHeader == IdImportHeader);
            //if (CheckHeader != null)
            //{
            //    foreach (var data in IdTmpPO)
            //    {
            //        if (data == IdImportHeader)
            //        {
            //            result = true;
            //        }
            //    }
            //}
            //else
            //{
            //    result = true;
            //}
            return result;
        }

        private async void DownloadFile(string id, string valData)
        {
            isLoading = true;
            alertMessage = null;
            try
            {

                var getPOId = FileResultPO.Where(i => i.IdImportHeader == Convert.ToInt32(id)).FirstOrDefault();
                if (getPOId != null)
                {
                    if (valData == "1")
                    {
                        var data = await PurchaseImportServices.GetImportFilePOById(getPOId.IdFileImage1.ToString(), loginService.activeUser.token);
                        if (data.Data != null)
                        {
                            var contentType = new MemoryStream(data.Data.fileContent);
                            using var streamRef = new DotNetStreamReference(stream: contentType);

                            await _jsModule.InvokeVoidAsync("exportStream", data.Data.fileName, streamRef);
                        }
                    }
                    else
                    {
                        var data = await PurchaseImportServices.GetImportFilePOById(getPOId.IdFileImage2.ToString(), loginService.activeUser.token);
                        if (data.Data != null)
                        {
                            var contentType = new MemoryStream(data.Data.fileContent);
                            using var streamRef = new DotNetStreamReference(stream: contentType);

                            await _jsModule.InvokeVoidAsync("exportStream", data.Data.fileName, streamRef);
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;

            StateHasChanged();
        }

        private async void DownloadFilePI(string id, string IdVendor, string IdHeader)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                var getPIId = FileResultPI.Where(i => i.IdImportHeader == Convert.ToInt32(id)).FirstOrDefault();
                if (getPIId != null)
                {
                    var data = await PurchaseImportServices.GetImportFilePIById(getPIId.IdFile.ToString(), IdVendor, IdHeader, loginService.activeUser.token);
                    if (data.Data != null)
                    {
                        var contentType = new MemoryStream(data.Data.fileContent);
                        using var streamRef = new DotNetStreamReference(stream: contentType);

                        await _jsModule.InvokeVoidAsync("exportStream", data.Data.fileName, streamRef);
                    }
                    else
                    {
                        alertMessage = "Download Failed. Please Check data or Signature data..!";
                    }
                }


            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;

            StateHasChanged();
        }

        private void EditETDETA(int Id)
        {

             IdHeader = 0;
             IdCode = string.Empty;
             SiteName = string.Empty;
             CategoryName = string.Empty;
             VendorName = string.Empty;
             SubmitFinanceDate = DateTime.MinValue;
             Payment = DateTime.MinValue;
             ETD = null;
             ETA = null;
             Remark = string.Empty;
             Note = string.Empty;

            var index = FileResult.FindIndex(detail => detail.Id == Id);
                if (index >= 0)
                {
                    var data = FileResult[index];
                    IdHeader = data.Id;
                    IdCode = data.IdCode;
                    SiteName = data.SiteName;
                    CategoryName = data.CategoryName;
                    VendorName = data.VendorName;
                    SubmitFinanceDate = data.SumbitFinanceDate;
                    Payment = data.Payment;
                    if (data.ETD != DateTime.MinValue)
                    {
                        ETD = data.ETD;
                    }
                    if (data.ETA != DateTime.MinValue)
                    {
                        ETA = data.ETA;
                    }
                    Note = data.Note;
                    StateHasChanged();
                }
        }

        private async Task SaveETDETA(int id)
        {
            try
            {
                QueryModel<ImportHeader> HeaderData = new QueryModel<ImportHeader>();
                HeaderData.Data = new ImportHeader();

                if (ETD != null && ETA != null)
                {
                    HeaderData.Data.Id = id;
                    HeaderData.Data.Note = Note;
                    HeaderData.Data.ETD = (DateTime)ETD;
                    HeaderData.Data.ETA = (DateTime)ETA;
                    HeaderData.userEmail = loginService.activeUser.userName;


                    bool checkRevise = FileResult.Where(x => x.Id == id && x.Status == 14).Any();

                    if (checkRevise == true)
                    {
                        HeaderData.Data.Status = 0;
                    }
                    else
                    {
                        HeaderData.Data.Status = 14;
                    }

                    var result = await PurchaseImportServices.EditImportHeaderETDETA(HeaderData, loginService.activeUser.token);
                    await LoadData("|*|");
                    StateHasChanged();

                }
                else
                {
                    alertMessage = "Invalid Data..!";
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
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
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;

                    await LoadData(compileCond);

                    var frpz = await PurchaseImportServices.GetImportTotalRow("4,7,9,14", loginService.activeUser.token, compileCond);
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

                var restRow = await PurchaseImportServices.GetImportTotalRow("4,7,9,14", loginService.activeUser.token, "|*|");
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

using AntDesign;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using OneOf.Types;
using SupplyChainApplication.Client.Pages.CrossDock;
using SupplyChainApplication.Client.Pages.Shrinkage;
using SupplyChainApplication.Client.Services.Shrinkage;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.ELogBook;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Monitoring;
using SupplyChainApplication.Shared.MainModel.ReceiveWMS;
using System.IO.Compression;
using System.Text;

namespace SupplyChainApplication.Client.Pages.ReceiveWMS
{
    public partial class ReceiveWMSDetail : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSReportReceiptTrailer> AddReceipt = new();
        private string ReceiptId = string.Empty;

        List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSDetail> FileResult = new();
        ReceiveWMSHeader Header = new ReceiveWMSHeader();
        List<ReceiveWMSStatus> Status = new List<ReceiveWMSStatus>();
        List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> Checker = new ();
        List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> TMPChecker = new();
        List<ReceiveWMSScaleData> ScaleData = new();
        List<SCALEItemUOM> UOM = new();

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        ReceiveWMSScaleData ScaleDataTmp = new();

        string TmpScaleId = string.Empty;
        string TmpLPN = string.Empty;
        string TmpItemNo = string.Empty;
        string TmpItemName = string.Empty;
        decimal TmpQty = 0;
        string TmpUOM = string.Empty;
        int TmpStatus = 0;
        int TmpStatusALL = 0;

        private bool ShowParentModal = false;
        private bool ShowConfirmModal = false;
        private string InputValue = string.Empty;

        private bool ShowParentModalAddReceipt = false;
        private bool ShowConfirmModalAddReceipt = false;

        SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSDetail tmpDetail = new();

        private string ItemNo;
        private string ItemName;
        private decimal CurrQty;
        private decimal EditQty;
        private int EditId;
        private string alertMessage;
        private bool userChoice;
        private bool isConfirmButtonClickedDeleteitem = false;
        private bool isConfirmButtonClickedSCALE = false;
        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;
        private bool isModalVisibleSCALE = false;
        private bool isModalVisibleDeletItem = false;
        private bool isLoading = false;

        private int editReceiptLineNumber = 0;
        private string editItemNo = string.Empty;
        private string editItemName = string.Empty;
        private decimal editOpenQty = 0;
        private decimal editAllocatedQty = 0;

        int StatusProcess = 0;

        string Remark = string.Empty;

        int FlagScale = 0;


        private bool isConfirmButtonClickedStatus = false;
        private bool isModalVisibleStatus = false;
        private int TypeDataStatus = 0;

        private bool selectAll;
        private List<ReceiveWMSScaleData> selectedItems = new();
        private List<ReceiveWMSScaleData> confirmedItems = new();


        IJSObjectReference _jsModule;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/KoliDetailInbond.razor.js");
            await LoadData();
            await LoadSCALE();
            selectedItems.Clear();
            selectAll = false;
            isLoading = false;
            StateHasChanged();
        }

        private async Task LoadData()
        {
            try
            {
                Header = new();
                QueryModel<ReceiveWMSHeader> TmpHeader = new QueryModel<ReceiveWMSHeader>();
                TmpHeader.Data = new ReceiveWMSHeader();
                TmpHeader.Data.ReceiveHeaderId = Id;
                TmpHeader.Data.Warehouse = loginService.activeUser.location;

                var data = await ReceiveWMSServices.GetReceiveWMSHeader(loginService.activeUser.token, TmpHeader);
                if (data.Data != null)
                {
                    Header = data.Data;
                }

                FileResult.Clear();
                QueryModel<ReceiveWMSHeader> Detail = new QueryModel<ReceiveWMSHeader>();
                Detail.Data = new ReceiveWMSHeader();
                Detail.Data.ReceiveHeaderId = Id;
                Detail.Data.Warehouse = loginService.activeUser.location;

                var val = await ReceiveWMSServices.GetReceiveWMSDetail(loginService.activeUser.token, Detail);
                if (val.Data != null)
                {
                    FileResult = val.Data;
                }


                Status.Clear();
                QueryModel<string> TmpVal = new QueryModel<string>();
                TmpVal.Data = string.Empty;

                var restRow = await ReceiveWMSServices.GetReceiveWMSStatus(loginService.activeUser.token, TmpVal);
                Status = restRow.Data;


                Checker.Clear();
                QueryModel<ReceiveWMSHeader> CheckerTmp = new QueryModel<ReceiveWMSHeader>();
                CheckerTmp.Data = new ReceiveWMSHeader();
                CheckerTmp.Data.ReceiveHeaderId = Id;
                CheckerTmp.Data.Warehouse = loginService.activeUser.location;

                var valChecker = await ReceiveWMSServices.GetReceiveWMSChecker(loginService.activeUser.token, CheckerTmp);
                if (valChecker.Data != null)
                {
                    Checker = valChecker.Data;
                }

                //if (FileResult.Count() != 0)
                //{
                //    await CheckUOM(FileResult);
                //}


                foreach (var lm in FileResult)
                    lm.AllocatedQty = 0;

                var groupedChecker = Checker
                    .Where(x => x.Status == 4)
                    .GroupBy(x => new { x.ItemNo, x.InternalReceiptLineNumber })
                    .Select(g => new
                    {
                        ItemNo = g.Key.ItemNo,
                        InternalReceiptLineNumber = g.Key.InternalReceiptLineNumber,
                        TotalQty = g.Sum(x => x.Qty)
                    });

                foreach (var checker in groupedChecker)
                {
                    var lmRows = FileResult.Where(x => x.ItemNo == checker.ItemNo && x.InternalReceiptLineNumber == checker.InternalReceiptLineNumber && x.Status == 4).ToList();

                    decimal remaining = checker.TotalQty;

                    for (int i = 0; i < lmRows.Count; i++)
                    {
                        var lm = lmRows[i];

                        if (remaining <= 0)
                            break;

                        decimal alloc = Math.Min(lm.OpenQty, remaining);

                        if (i == lmRows.Count - 1 && remaining > alloc)
                        {
                            alloc = remaining;
                        }

                        lm.AllocatedQty = alloc;
                        remaining -= alloc;
                    }
                }


                StateHasChanged();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task CheckerTempData(string ItemNo, int LineNumber)
        {
            TMPChecker.Clear();
            TMPChecker = Checker.Where(x => x.ItemNo == ItemNo && x.InternalReceiptLineNumber == LineNumber).OrderByDescending(x => x.AuditDateTime).ToList();
        }

        private async Task RejectChecker(string ReceiveCheckerHeaderId, string ItemNo)
        {
            try
            {
                isLoading = true;

                QueryModel<ReceiveWMSHeaderDetail> data = new QueryModel<ReceiveWMSHeaderDetail>();
                data.Data = new ReceiveWMSHeaderDetail();

                SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker tmp = new();
                tmp.ReceiveCheckerHeaderId = ReceiveCheckerHeaderId;
                tmp.Status = 5;

                data.Data.ReceiveWMSChecker.Add(tmp);
                data.Data.ReceiveWMSHeader.Warehouse = loginService.activeUser.location;
                data.userEmail = loginService.activeUser.userName;

                await ReceiveWMSServices.UpdateReceiveWMSCheckerStatus(loginService.activeUser.token, data);
                await LoadData();

                TMPChecker.Clear();
                TMPChecker = Checker.Where(x => x.ItemNo == ItemNo).ToList();

                isLoading = false;
                StateHasChanged();

            }
            catch (Exception ex)
            {
                ex.ToString();
            }

        }

        private async Task LoadSCALE()
        {

            try
            {
                ScaleData.Clear();
                QueryModel<ReceiveWMSScaleData> TmpHeader = new QueryModel<ReceiveWMSScaleData>();
                TmpHeader.Data = new ReceiveWMSScaleData();
                TmpHeader.Data.ReceiveHeaderId = Id;
                TmpHeader.Data.LicencePlate = loginService.activeUser.location;

                var data = await ReceiveWMSServices.GetReceiveWMSSCALE(loginService.activeUser.token, TmpHeader);
                if (data.Data != null)
                {
                    ScaleData = data.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            try
            {
                if (choice == true && isConfirmButtonClicked == true)
                {
                    await Confirm();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            isModalVisible = false;
            StateHasChanged();

        }

        private void ConfirmAsync(int status)
        {
            try
            {
                isConfirmButtonClicked = true;
                isModalVisible = true;
                StatusProcess = status;

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();

        }

        private void SCLEAsync(int flag)
        {
            try
            {
                isConfirmButtonClickedSCALE = true;
                isModalVisibleSCALE = true;
                FlagScale = flag;

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();

        }

        private void DeleteAsync(int ReceiptLineNumber, string ItemNo, string ItemName)
        {
            try
            {
                isConfirmButtonClickedDeleteitem = true;
                isModalVisibleDeletItem = true;
                editReceiptLineNumber = ReceiptLineNumber;
                editItemNo = ItemNo;
                editItemName = ItemName;

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();

        }

        private async Task HandleUserChoiceAsyncSCALE(bool choice)
        {
            if (_isProcessing || isLoading) return;

            try
            {
                if (choice == true && isConfirmButtonClickedSCALE == true && FlagScale == 1)
                {
                    await SentDataScale();
                }
                else if(choice == true && isConfirmButtonClickedSCALE == true && FlagScale == 2)
                {
                    await LocateDataScale();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            {
                isConfirmButtonClickedSCALE = false;
                FlagScale = 0;
                isModalVisibleSCALE = false;
            }
        }

        private async Task HandleUserChoiceAsyncDeleteItem(bool choice)
        {
            try
            {
                if (choice == true && isConfirmButtonClickedDeleteitem == true )
                {
                    await DeleteItemData();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            isConfirmButtonClickedDeleteitem = false;
            editReceiptLineNumber = 0;
            isModalVisibleDeletItem = false;
            StateHasChanged();

        }

        private async Task Confirm()
        {
            isLoading = true;

            await LoadData();
            await LoadSCALE();


            try
            {      
                if (StatusProcess == 3)
                {
                    QueryModel<ReceiveWMSHeader> dataDetail = new QueryModel<ReceiveWMSHeader>();
                    dataDetail.Data = new ReceiveWMSHeader();

                    dataDetail.Data.ReceiveHeaderId = Id;
                    dataDetail.Data.Warehouse = Header.Warehouse;
                    dataDetail.Data.Status = StatusProcess;
                    dataDetail.userEmail = loginService.activeUser.userName;

                    var result = await ReceiveWMSServices.UpdateReceiveWMSHeaderStatus(loginService.activeUser.token, dataDetail);
                    if (result.isSuccess == true)
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Success..!");
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                    }
                }
                else
                {
                    if (CheckDispoCode(Checker) == false)
                    {
                        if (await CheckContainer(Checker) == false)
                        {
                            var CheckLPN = await CheckLPNVal(Checker);

                            if (CheckLPN.Count() == 0)
                            {
                                if (FileResult.Where(y => y.Status == 4).Sum(x => x.DifferentQty) == 0)
                                {
                                    QueryModel<ReceiveWMSHeader> dataDetail = new QueryModel<ReceiveWMSHeader>();
                                    dataDetail.Data = new ReceiveWMSHeader();

                                    dataDetail.Data.ReceiveHeaderId = Id;
                                    dataDetail.Data.Warehouse = Header.Warehouse;
                                    dataDetail.Data.Status = StatusProcess;
                                    dataDetail.userEmail = loginService.activeUser.userName;

                                    var result = await ReceiveWMSServices.UpdateReceiveWMSHeaderStatus(loginService.activeUser.token, dataDetail);
                                    if (result.isSuccess == true)
                                    {
                                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Success..!");
                                    }
                                    else
                                    {
                                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                                    }
                                }
                                else
                                {
                                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Total quantity does not match..!");
                                }
                            }
                            else
                            {
                                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Duplicate LPN..| " + string.Join(";", CheckLPN));
                            }
                        }
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "DispositionCode is null..!");
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            StatusProcess = 0;
            await LoadData();
            await LoadSCALE();

            isLoading = false;
            StateHasChanged();
        }

        private bool _isProcessing = false;
        private async Task SentDataScale()
        {

            if (_isProcessing || isLoading) return;

            _isProcessing = true;
            isLoading = true;

            try
            {
                await LoadData();
                await LoadSCALE();

                List<ReceiveWMSScaleData> ValData = ScaleData.Where(x => x.Status == 6).ToList();
                if (ValData.Count != 0)
                {
                    int batchSize = 30;
                    int totalBatches = (int)Math.Ceiling((double)ValData.Count / batchSize);

                    for (int i = 0; i < totalBatches; i++)
                    {
                        var batch = ValData.Skip(i * batchSize).Take(batchSize).ToList();

                        QueryModel<ReceiveWMSGeneralModel> dataDetail = new QueryModel<ReceiveWMSGeneralModel>
                        {
                            Data = new ReceiveWMSGeneralModel
                            {
                                ReceiveWMSScaleData = batch,
                                Warehouse = Header.Warehouse
                            },
                            userEmail = loginService.activeUser.userName,
                            userAction = Guid.NewGuid().ToString()
                        };

                        await ReceiveWMSServices.receiptcheckin(loginService.activeUser.token, dataDetail);


                    }

                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Success..!");





                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "No Data Sent..!");
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            finally
            {
                StatusProcess = 0;
                await Task.Delay(TimeSpan.FromMicroseconds(20));
                await LoadData();
                await LoadSCALE();
                isLoading = false;
                _isProcessing = false;
                StateHasChanged();
            }
        }

        private async Task LocateDataScale()
        {    
            isLoading = true;

            await LoadData();
            await LoadSCALE();


            try
            {
                List<ReceiveWMSScaleData> ValData = ScaleData.Where(x => x.Status == 7).ToList();

                if (ValData.Count != 0)
                {
                    QueryModel<ReceiveWMSGeneralModel> dataDetail = new QueryModel<ReceiveWMSGeneralModel>();
                    dataDetail.Data = new ReceiveWMSGeneralModel();

                    dataDetail.Data.ReceiveWMSScaleData = ValData;
                    dataDetail.Data.Warehouse = Header.Warehouse;
                    dataDetail.userEmail = loginService.activeUser.userName;

                    var result = await ReceiveWMSServices.LocatePending(loginService.activeUser.token, dataDetail);
                    if (result.isSuccess == true)
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Success..!");
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "No Data Locate..!");
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            StatusProcess = 0;
            await LoadData();
            await LoadSCALE();

            isLoading = false;
            StateHasChanged();
        }

        private async void PrepareUpdateQty(int ReceiptLineNumber, string ItemNo, string ItemName,  decimal OpenQty)
        {
            editReceiptLineNumber = ReceiptLineNumber;
            editItemNo = ItemNo;
            editItemName = ItemName;
            editOpenQty = OpenQty;
            editAllocatedQty = 0;

        }

        private async void ClearEdit()
        {
            editReceiptLineNumber = 0;
            editItemNo = string.Empty;
            editItemName = string.Empty;
            editOpenQty = 0;
            editAllocatedQty = 0;
        }

        private async Task UpdateQty()
        {
            isLoading = true;


            await LoadData();
            await LoadSCALE();

            try
            {
                var dataEdit = FileResult.Where(x => x.InternalReceiptLineNumber == editReceiptLineNumber).ToList();

                if (editAllocatedQty <= dataEdit.FirstOrDefault().OriginalTotalQuantity)
                {
                    dataEdit.FirstOrDefault().AllocatedQty = editAllocatedQty;

                    if (dataEdit != null)
                    {
                        QueryModel<ReceiveWMSHeaderDetail> tmp = new();
                        tmp.Data = new();
                        tmp.Data.ReceiveWMSHeader.Warehouse = loginService.activeUser.location;
                        tmp.Data.ReceiveWMSHeader.AuditUserName = loginService.activeUser.userName;
                        tmp.Data.ReceiveWMSDetail = dataEdit;
                        tmp.userEmail = loginService.activeUser.userName;

                        var valData = await ReceiveWMSServices.DetailUpdateQty(loginService.activeUser.token, tmp);

                        if (valData.isSuccess == true)
                        {

                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Update Failed..!");
                        }

                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Maximum allowed: ["+dataEdit.FirstOrDefault().OriginalTotalQuantity+"]. Cannot exceed the original PO quantity.");
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            await LoadData();
            await LoadSCALE();

            isLoading = false;
            StateHasChanged();
        }

        private async Task DeleteItemData()
        {
            isLoading = true;

            await LoadData();
            await LoadSCALE();

            try
            {
                var dataLine = FileResult.Where(x => x.ItemNo == editItemNo).ToList();
                var dataChecker = Checker.Any(x => x.ItemNo == editItemNo && x.Status == 4);

                if (dataLine.Count() == 1 && dataChecker == true)
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data checker already exist..!");
                }
                else
                {
                    var dataEdit = FileResult.Where(x => x.InternalReceiptLineNumber == editReceiptLineNumber).ToList();

                    if (dataEdit != null)
                    {
                        QueryModel<ReceiveWMSHeaderDetail> tmp = new();
                        tmp.Data = new();
                        tmp.Data.ReceiveWMSHeader.Warehouse = loginService.activeUser.location;
                        tmp.Data.ReceiveWMSHeader.AuditUserName = loginService.activeUser.userName;
                        tmp.Data.ReceiveWMSDetail = dataEdit;
                        tmp.userEmail = loginService.activeUser.userName;

                        var valData = await ReceiveWMSServices.DeletedReceiptDetails(loginService.activeUser.token, tmp);

                        if (valData.isSuccess == true)
                        {

                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Update Failed..!");
                        }
                    }
                }






            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            await LoadData();
            await LoadSCALE();

            isLoading = false;
            StateHasChanged();
        }


        private async Task LPNPreview(string Id, string LicensePlate)
        {
            isLoading = true;
            try
            {
                QueryModel<ReceiveWMSHeader> TmpHeader = new();
                TmpHeader.Data = new();
                if (LicensePlate == string.Empty)
                {
                    TmpHeader.Data.ReceiveHeaderId = Id;
                    TmpHeader.Data.Warehouse = loginService.activeUser.location;
                }
                else
                {
                    TmpHeader.Data.ReceiveHeaderId = Id;
                    TmpHeader.Data.TrailerId = LicensePlate;
                    TmpHeader.Data.Warehouse = loginService.activeUser.location;
                }

                var result = await ReceiveWMSServices.ReceiveWMSGetReportLPN(loginService.activeUser.token, TmpHeader);

                if (result.isSuccess == true)
                {
                    var base64 = Convert.ToBase64String(result.Data);
                    var url = $"data:application/pdf;base64,{base64}";
                    await _jsModule.InvokeVoidAsync("openPdf", url);
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }


        internal string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        private async Task DetailItem(string Id)
        {
            tmpDetail = FileResult.Where(x => x.ReceiveDetailId == Id).FirstOrDefault();

        }

        private async Task CheckUOM(List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSDetail> DetailItem)
        {

            try
            {
                foreach (var group in DetailItem.GroupBy(x => x.ItemNo))
                {
                    var dataDetail = new QueryModel<ReceiveWMSHeaderDetail>
                    {
                        Data = new ReceiveWMSHeaderDetail(),
                        userEmail = loginService.activeUser.userName
                    };

                    var tmpVal = new SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker
                    {
                        ItemNo = group.Key
                    };

                    dataDetail.Data.ReceiveWMSHeader.Warehouse = Header.Warehouse;
                    dataDetail.Data.ReceiveWMSChecker.Add(tmpVal);

                    var result = await ReceiveWMSServices.GetItemUOMs(loginService.activeUser.token, dataDetail);

                    if (result.isSuccess)
                    {
                        var newItems = result.Data;
                        if (newItems != null)
                        {
                            foreach (var newItem in newItems)
                            {
                                var existing = UOM.FirstOrDefault(x =>
                                    x.Sequence == newItem.Sequence &&
                                    x.Item.Equals(newItem.Item, StringComparison.OrdinalIgnoreCase) &&
                                    x.QuantityUM.Equals(newItem.QuantityUM, StringComparison.OrdinalIgnoreCase)
                                );

                                if (existing != null)
                                {
                                    existing.ConversionQty = newItem.ConversionQty;
                                    existing.Description = newItem.Description;
                                    existing.DimensionUM = newItem.DimensionUM;
                                    existing.InternalItemUM = newItem.InternalItemUM;
                                }
                                else
                                {
                                    UOM.Add(newItem);
                                }
                            }
                        }
                    }
                    else
                    {
                        await _jsModule.InvokeVoidAsync("showAlert", result.ErrorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            finally
            {
                StateHasChanged();
            }
        }

        private async Task<bool> CheckContainer(List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> Checker)
        {
            bool resultData = false;

            List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> dataChecker = new();

            try
            {
                foreach (var group in Checker.Where(y => y.Status == 4).GroupBy(x => x.LicencePlate))
                {
               
                    var tmpVal = new SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker
                    {
                        LicencePlate = group.Key
                    };

                    dataChecker.Add(tmpVal);

                }

                var dataDetail = new QueryModel<ReceiveWMSHeaderDetail>
                {
                    Data = new ReceiveWMSHeaderDetail(),
                    userEmail = loginService.activeUser.userName
                };

                dataDetail.Data.ReceiveWMSHeader.Warehouse = Header.Warehouse;
                dataDetail.Data.ReceiveWMSChecker = dataChecker;

                var result = await ReceiveWMSServices.ContainersValidate(loginService.activeUser.token, dataDetail);

                if (result.isSuccess)
                {
                    var Lpn = result.Data;
                    if (Lpn != null)
                    {
                        foreach (var datVal in Lpn)
                        {
                            if (datVal.ErrorCode != "null" && datVal.ErrorCode != null)
                            {
                                await _jsModule.InvokeVoidAsync("showAlert", datVal.Message);
                                resultData = true;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", result.ErrorMessage);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            finally
            {
                StateHasChanged();
            }
            return resultData;
        }

        private async Task<List<string>> CheckLPNVal(List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> Checker)
        {
            List<string> resultData = new();

            try
            {
                if (Checker != null && Checker.Count > 0)
                {
                    //var duplicateLPN = Checker
                    //    .GroupBy(c => c.LicencePlate) 
                    //    .Where(g => g.Count() > 1) 
                    //    .Select(g => g.Key)
                    //    .ToList();

                    var duplicateLPN = Checker
                        .Where(c => c.Status == 4) // hanya ambil data dengan Status = 4
                        .GroupBy(c => c.LicencePlate)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key)
                        .ToList();

                    if (duplicateLPN.Any())
                    {
                        resultData = duplicateLPN; 
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            finally
            {
                StateHasChanged();
            }
            return resultData;
        }

        private bool CheckDispoCode(List<SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSChecker> Checker)
        {
            bool resultData = false;
            try
            {
                var val = Checker.Where(x => x.Status == 4 && x.DispositionCode == "" && x.DispositionCodeName == "");
                if (val.Count() >= 1)
                {
                    resultData = true;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return resultData;
        }

        private void DetailUOM(ReceiveWMSScaleData data)
        {
            ScaleDataTmp = data;
        }

        private void EditStatus(string ScaleId, string LPN, string ItemNo, string ItemName, decimal Qty, string UOM, int Status)
        {
            TmpScaleId = ScaleId;
            TmpLPN = LPN;
            TmpItemNo = ItemNo;
            TmpItemName = ItemName;
            TmpQty = Qty;
            TmpUOM = UOM;
            TmpStatus = Status;

            StateHasChanged();
        }

        private async Task EditStatus()
        {
            isLoading = true;
            try
            {

                QueryModel<ReceiveWMSGeneralModel> data = new QueryModel<ReceiveWMSGeneralModel>();
                data.Data = new ReceiveWMSGeneralModel();

                ReceiveWMSScaleData tmp = new();
                tmp.ReceiveScaleId = TmpScaleId;
                tmp.Status = TmpStatus;

                data.Data.ReceiveWMSScaleData.Add(tmp);
                data.Data.Warehouse = loginService.activeUser.location;
                data.userEmail = loginService.activeUser.userName;

                await ReceiveWMSServices.UpdateReceiveWMSSCALEStatus(loginService.activeUser.token, data);
             

            }
            catch (Exception ex)
            {
                ex.ToString();
            }


            await LoadData();
            await LoadSCALE();

            TmpScaleId = string.Empty;
            TmpLPN = string.Empty;
            TmpItemNo = string.Empty;
            TmpItemName = string.Empty;
            TmpQty = 0;
            TmpUOM = string.Empty;
            TmpStatus = 0;

            isLoading = false;
            StateHasChanged();

        }

        private void ShowModalParent()
        {
            InputValue = string.Empty;
            ShowParentModal = true;
        }

        private void ShowModalParentAddReceipt()
        {
            AddReceipt.Clear();
            ReceiptId = string.Empty;
            ShowParentModalAddReceipt = true;
        }

        private void ShowConfirm()
        {
            ShowConfirmModal = true;
        }

        private async Task HandleConfirmOk()
        {
            isLoading = true;
            await LoadData();
            await LoadSCALE();

            try
            {
                bool dataResult = true;
                var GetData = FileResult.Where(x => x.ReceiptId == InputValue).ToList();

                if (GetData.Count() != 0)
                {
                    foreach (var value in GetData)
                    {
                        var dataLine = FileResult.Where(x => x.InternalReceiptLineNumber == value.InternalReceiptLineNumber).ToList();
                        var dataChecker = Checker.Any(x => x.InternalReceiptLineNumber == value.InternalReceiptLineNumber && x.Status == 4);
                        if (dataLine.Count() == 1 && dataChecker == true)
                        {
                            dataResult = true;
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data checker already exist..!");
                            break;
                        }
                        else
                        {
                            dataResult = false;
                        }
                    }
                }
                else
                {
                    isLoading = false;
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "No Receipt Not Found..!");
                }


                if (dataResult == false)
                {
                    QueryModel<ReceiveWMSHeaderDetail> tmp = new();
                    tmp.Data = new();
                    tmp.Data.ReceiveWMSHeader.Warehouse = loginService.activeUser.location;
                    tmp.Data.ReceiveWMSHeader.AuditUserName = loginService.activeUser.userName;
                    tmp.Data.ReceiveWMSDetail = GetData;
                    tmp.userEmail = loginService.activeUser.userName;

                    var valData = await ReceiveWMSServices.DeletedReceipt(loginService.activeUser.token, tmp);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            await LoadData();
            await LoadSCALE();

            ShowConfirmModal = false;
            ShowParentModal = false;

            isLoading = false;
            StateHasChanged();
        }

        private async Task NoticeWithIcon(NotificationType type, string Desc)
        {
            await _notice.Open(new NotificationConfig()
            {
                Message = "Notification",
                Description = Desc,
                Duration = 3,
                NotificationType = type
            });
        }

        private async Task GetTrailer()
        {
            isLoading = true;

            AddReceipt.Clear();
            QueryModel<ReceiveWMSReportReceiptTrailer> Trailer = new QueryModel<ReceiveWMSReportReceiptTrailer>();
            Trailer.Data = new();
            Trailer.Data.Warehouse = loginService.activeUser.location;
            Trailer.Data.TrailerId = Header.TrailerId;
            Trailer.Data.ReceiptId = ReceiptId;

            var data = await ReceiveWMSServices.GetReceiveDataTrailerAddReceipt(loginService.activeUser.token, Trailer);
            if (data.Data != null)
            {
                AddReceipt = data.Data;
            }
            isLoading = false;

            StateHasChanged();
        }


        private async Task SaveButtonOk()
        {
            isLoading = true;

            try
            {
                if (AddReceipt.Any(x => x.TrailingStatus == "Check In Pending" && x.LeadingStatus == "Check In Pending"))
                {
                    QueryModel<ReceiveWMSHeaderDetail> TmpTrailer = new QueryModel<ReceiveWMSHeaderDetail>();
                    TmpTrailer.Data = new();
                    TmpTrailer.Data.ReceiveWMSHeader.Warehouse = AddReceipt.FirstOrDefault()?.Warehouse;

                    var sourceId = AddReceipt
                                   .Where(f => !string.IsNullOrEmpty(f.SourceId))
                                   .GroupBy(f => f.SourceId)
                                   .Select(g => g.Key)
                                   .Take(50)
                                   .ToList();

                    TmpTrailer.Data.ReceiveWMSHeader.SourceId = string.Join(",", sourceId);

                    var sourceName = AddReceipt
                                        .Where(f => !string.IsNullOrEmpty(f.SourceName))
                                        .GroupBy(f => f.SourceName)
                                        .Select(g => g.Key)
                                        .Take(100)
                                        .ToList();

                    TmpTrailer.Data.ReceiveWMSHeader.SourceName = string.Join(",", sourceName);
                    TmpTrailer.userEmail = loginService.activeUser.userName;

                    foreach (var valData in AddReceipt)
                    {
                        var receiveDetail = new SupplyChainApplication.Shared.MainModel.ReceiveWMS.ReceiveWMSDetail
                        {
                            ReceiveDetailId = Guid.NewGuid().ToString(),
                            ReceiveHeaderId = Header.ReceiveHeaderId,
                            ReceiptId = valData.ReceiptId,
                            ReceiptType = valData.ReceiptType,
                            PurchaseOrderId = valData.PurchaseOrderId,
                            PurchaseOrderLineNumber = valData.PurchaseOrderLineNumber,
                            InternalOrderLineNumber = valData.InternalOrderLineNumber,
                            InternalReceiptNumber = valData.InternalReceiptNum,
                            InternalReceiptLineNumber = valData.InternalReceiptLineNum,
                            ERPOrderLineNum = valData.ErpOrderLineNum.ToString(),
                            ItemNo = valData.Item,
                            ItemName = valData.ItemDesc,
                            OriginalTotalQuantity = valData.OriginalTotalQuantityPO,
                            TotalQty = valData.TotalQty,
                            OpenQty = valData.OpenQty,
                            ReceivedQty = valData.ReceivedQty,
                            AllocatedQty = 0, // default kosong
                            UOM = valData.UOM,
                            LotControlled = valData.LotControlled == "Yes" ? true : false,
                            Notes = valData.Notes,
                            Status = 4,
                            Remarks = string.Empty,
                            AuditUserName = loginService.activeUser.userName,
                            AuditDateTime = DateTime.Now,
                            AuditActivity = "I",

                            UserDef1 = valData.UserDef1 ?? string.Empty,
                            Length = valData.Length,
                            Width = valData.Width,
                            Height = valData.Height,
                            DimensionUm = valData.DimensionUm ?? string.Empty,
                            Volume = valData.Volume,
                            TotalVolume = valData.TotalVolume,
                            Weight = valData.Weight,
                            WeightUm = valData.WeightUm ?? string.Empty,
                            TotalWeight = valData.TotalWeight,
                            ItemCategory1 = valData.ItemCategory1 ?? string.Empty,
                            ItemCategory2 = valData.ItemCategory2 ?? string.Empty,
                            ItemCategory3 = valData.ItemCategory3 ?? string.Empty,
                            ItemCategory4 = valData.ItemCategory4 ?? string.Empty,
                            ItemCategory5 = valData.ItemCategory5 ?? string.Empty,
                            ItemCategory6 = valData.ItemCategory6 ?? string.Empty,
                            NoSuratJalan = valData.NoSuratJalan ?? string.Empty

                        };

                        TmpTrailer.Data.ReceiveWMSDetail.Add(receiveDetail);
                    }


                    var ValResult = await ReceiveWMSServices.InsertReceiveWMSDetail(loginService.activeUser.token, TmpTrailer);
                    if (ValResult.isSuccess == true)
                    {
                        await NoticeWithIcon(NotificationType.Success, "Insert Data Success !");

                    }
                    else
                    {
                        await NoticeWithIcon(NotificationType.Error, ValResult.ErrorMessage);
                    }
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Status must be Check In Pending !");
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                isLoading = false;
            }

            isLoading = false;
            await LoadData();
            await LoadSCALE();
            StateHasChanged();

        }

        private void onClickUpdateStatus()
        {
            selectAll = false;
            selectedItems = new();
            confirmedItems = new();
            TmpStatusALL = 0;
        }

        private void ToggleSelectAll(ChangeEventArgs e)
        {
            selectAll = (bool)e.Value;
            if (selectAll)
                selectedItems = ScaleData.ToList();
            else
                selectedItems.Clear();
        }

        private void ToggleSelectItem(ChangeEventArgs e, ReceiveWMSScaleData item)
        {
            bool isChecked = (bool)e.Value;
            if (isChecked)
            {
                if (!selectedItems.Contains(item))
                    selectedItems.Add(item);
            }
            else
            {
                selectedItems.Remove(item);
                selectAll = false;
            }
        }

        private async Task SaveUpdateStatus()
        {
            confirmedItems = selectedItems.ToList();
            isLoading = true;
            try
            {
                if (confirmedItems.Count > 0)
                {
                    foreach (var dataValTmp in confirmedItems)
                    {
                        dataValTmp.Status = TmpStatusALL;
                    }

                    QueryModel<ReceiveWMSGeneralModel> DataTmp = new QueryModel<ReceiveWMSGeneralModel>();
                    DataTmp.Data = new();
                    DataTmp.Data.Warehouse = loginService.activeUser.location;
                    DataTmp.Data.ReceiveWMSScaleData = confirmedItems;

                    var data = await ReceiveWMSServices.UpdateReceiveWMSSCALE(loginService.activeUser.token, DataTmp);
                    if (data.Data != null)
                    {
                        await OnInitializedAsync();
                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "No Data Selected..!");
                }
             
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

    }
}

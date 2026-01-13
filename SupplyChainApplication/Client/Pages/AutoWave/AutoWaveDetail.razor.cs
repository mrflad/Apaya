using AntDesign;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using OneOf.Types;
using SupplyChainApplication.Client.Services.ReceiveWMS;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.AutoWave;

namespace SupplyChainApplication.Client.Pages.AutoWave
{
    public partial class AutoWaveDetail : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        AutoWaveData FileResult = new();
        List<AutoWaveStatus> Status = new List<AutoWaveStatus>();
        IJSObjectReference _jsModule;
        private bool isLoading = false;
        string IdSplitTracking = string.Empty;


        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;

        private bool isConfirmButtonClickedDeleteItem = false;
        private bool isModalVisibleDeleteItem = false;
        private int Process = 0;

        private bool selectAll;
        private List<SupplyChainApplication.Shared.MainModel.AutoWave.AutoWaveDetail> selectedItems = new();

        string editAutoWaveDetailId = string.Empty;
        string editItemNo = string.Empty;
        string editItemName = string.Empty;
        string editISN = string.Empty;
        string editTRNo = string.Empty;
        decimal editQty = 0;
        decimal editAllQty = 0;



        private string searchText;
        private string SearchText
        {
            get => searchText;
            set
            {
                if (searchText != value)
                {
                    searchText = value;
                    selectedItems.Clear();
                    selectAll = false;

                }
            }
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/KoliDetailInbond.razor.js");
            await LoadData();
            ClearEdit();
            SearchText = string.Empty;
            selectedItems.Clear();
            isLoading = false;
            StateHasChanged();
        }

        private async Task LoadData()
        {
            try
            {
                FileResult = new();

                AutoWaveHeader Header = new();
                Header.AutoWaveHeaderId = Id;
                Header.LocationCode = loginService.activeUser.location;

                QueryModel<AutoWaveData> Data = new QueryModel<AutoWaveData>();
                Data.Data = new AutoWaveData();
                Data.Data.AutoWaveHeader = Header;

                var val = await AutoWaveServices.GetAutoWaveData(loginService.activeUser.token, Data);
                if (val.Data != null)
                {
                    FileResult = val.Data;
                }

                Status.Clear();
                QueryModel<string> TmpVal = new QueryModel<string>();
                TmpVal.Data = string.Empty;

                var restRow = await AutoWaveServices.GetAutoWaveStatus(loginService.activeUser.token, TmpVal);
                Status = restRow.Data;

                StateHasChanged();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private void ConfirmAsync(int Proc)
        {
            try
            {
                isConfirmButtonClicked = true;
                isModalVisible = true;
                Process = Proc;

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();

        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            try
            {
                if (choice == true && isConfirmButtonClicked == true)
                {
                    if (Process == 1)
                    {
                        await Confirm();
                    }

                    if (Process == 2)
                    {
                        await Cancel();
                    }


                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            Process = 0;
            isModalVisible = false;
            StateHasChanged();

        }

        private async Task DeleteAsync()
        {
            try
            {
                if (selectedItems.Any())
                {
                    isConfirmButtonClickedDeleteItem = true;
                    isModalVisibleDeleteItem = true;
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "No Select Data..!");
                }



            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();

        }

        private async Task HandleUserChoiceAsyncDeleteItem(bool choice)
        {
            try
            {
                if (choice == true && isConfirmButtonClickedDeleteItem == true)
                {
                    await DeleteItemConfirm();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            selectedItems.Clear();
            searchText = string.Empty;
            isModalVisibleDeleteItem = false;
            StateHasChanged();

        }

        private async Task DeleteItemConfirm()
        {
            isLoading = true;

            try
            {
                selectedItems.ForEach(x =>
                {
                    x.Active = false;
                    x.AuditUserName = loginService.activeUser.userName;
                    x.AuditDateTime = DateTime.Now;
                    x.AuditActivity = "U";
                });


                QueryModel<AutoWaveData> AutoWaveData = new QueryModel<AutoWaveData>();
                AutoWaveData.Data = new AutoWaveData();


                AutoWaveHeader Header = new();
                Header.LocationCode = loginService.activeUser.location;

                AutoWaveData.Data.AutoWaveHeader = Header;
                AutoWaveData.Data.AutoWaveDetail = selectedItems;
                AutoWaveData.userEmail = loginService.activeUser.userName;

                var result = await AutoWaveServices.UpdateAutoWaveDetailStatus(loginService.activeUser.token, AutoWaveData);
                if (result.isSuccess == true)
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Success..!");
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            await LoadData();
            isLoading = false;
            StateHasChanged();
        }

        private async Task Confirm()
        {
            isLoading = true;

            try
            {
                
                QueryModel<AutoWaveData> AutoWaveData = new QueryModel<AutoWaveData>();
                AutoWaveData.Data = new AutoWaveData();
                AutoWaveData.Data = FileResult;
                AutoWaveData.userEmail = loginService.activeUser.userName;

                var result = await AutoWaveServices.SentScale(loginService.activeUser.token, AutoWaveData);
                if (result.isSuccess == true)
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Success..!");
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            await LoadData();
            isLoading = false;
            StateHasChanged();
        }

        private async Task Cancel()
        {
            isLoading = true;

            try
            {

                QueryModel<AutoWaveHeader> AutoWaveHeader = new QueryModel<AutoWaveHeader>();
                AutoWaveHeader.Data = new AutoWaveHeader();
                AutoWaveHeader.Data.LocationCode = loginService.activeUser.location;
                AutoWaveHeader.Data.InternalLaunchNum = "0";
                AutoWaveHeader.Data.IdStatus = 3;
                AutoWaveHeader.Data.AutoWaveHeaderId = FileResult.AutoWaveHeader.AutoWaveHeaderId;
                AutoWaveHeader.userEmail = loginService.activeUser.userName;

                var result = await AutoWaveServices.UpdateAutoWaveHeaderById(loginService.activeUser.token, AutoWaveHeader);
                if (result.isSuccess == true)
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Success..!");
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            await LoadData();
            isLoading = false;
            StateHasChanged();
        }

        private void SelectSplitTrackingId( string Id)
        {
            IdSplitTracking = Id;
        }

        private void ToggleSelectAll(ChangeEventArgs e)
        {
            selectAll = (bool)e.Value;
            if (selectAll)
            {
                selectedItems = FileResult.AutoWaveDetail.ToList();
                searchText = string.Empty;
            }
            else
            {
                selectedItems.Clear();
                searchText = string.Empty;
            }
             
        }

        private void ToggleSelectItem(ChangeEventArgs e, SupplyChainApplication.Shared.MainModel.AutoWave.AutoWaveDetail item)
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

        private void ToggleSelectTR(ChangeEventArgs e, string isn)
        {
            bool isChecked = (bool)e.Value;

            var dataVal = FileResult.AutoWaveDetail
                .Where(x => x.InternalShipNum == isn)
                .ToList();

            if (isChecked)
            {
                foreach (var item in dataVal)
                {
                    if (!selectedItems.Any(s => s.AutoWaveDetailId == item.AutoWaveDetailId))
                    {
                        selectedItems.Add(item);
                    }
                }
            }
            else
            {
                selectedItems.RemoveAll(x => x.InternalShipNum == isn);
                selectAll = false;
            }
        }


        private bool IsGroupSelected(string isn)
        {
            var groupItems = FileResult.AutoWaveDetail
                .Where(x => x.InternalShipNum == isn)
                .ToList();

            if (!groupItems.Any())
                return false;

            return groupItems.All(g =>
                selectedItems.Any(s => s.AutoWaveDetailId == g.AutoWaveDetailId));
        }



        private IEnumerable<SupplyChainApplication.Shared.MainModel.AutoWave.AutoWaveDetail> FilteredData =>
        FileResult.AutoWaveDetail
            .Where(t => t.Active)
            .Where(t =>
                string.IsNullOrWhiteSpace(searchText) ||

                (t.TransferRequestNo?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (t.ItemNo?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (t.ItemName?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (t.ToSiteId?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (t.ToSiteName?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false)
            )
            .OrderBy(x => x.ToSiteId)
            .ThenBy(x => x.ItemNo);

        private async void PrepareUpdateQty(string AutoWaveDetailId, string ISN, string TRNo , string ItemNo, string ItemName, decimal Qty)
        {
            editAutoWaveDetailId = AutoWaveDetailId;
            editISN = ISN;
            editTRNo = TRNo;
            editItemNo = ItemNo;
            editItemName = ItemName;
            editQty = Qty;
            editAllQty = 0;
        }

        private async void ClearEdit()
        {
            editAutoWaveDetailId = string.Empty;
            editISN = string.Empty;
            editTRNo = string.Empty;
            editItemNo = string.Empty;
            editItemName = string.Empty;
            editQty = 0;
            editAllQty = 0;
        }

        private async Task UpdateQty()
        {
            isLoading = true;

            await LoadData();

            try
            {
                if (editAllQty != 0)
                {
                    var dataEdit = FileResult.AutoWaveDetail.Where(x => x.AutoWaveDetailId == editAutoWaveDetailId).ToList();

                    if (editAllQty <= dataEdit.FirstOrDefault().QtyBase)
                    {
                        dataEdit.FirstOrDefault().QtyBase = editAllQty;

                        if (dataEdit != null)
                        {
                            QueryModel<AutoWaveDetailSplit> tmp = new();
                            tmp.Data = new();
                            tmp.locationid = Convert.ToInt32(loginService.activeUser.location);
                            tmp.Data.AuditUserName = loginService.activeUser.userName;
                            tmp.Data.AutoWaveDetailId = editAutoWaveDetailId;
                            tmp.Data.QtyBase = dataEdit.FirstOrDefault()?.QtyBase ?? 0;

                            var valData = await AutoWaveServices.UpdateAutoWaveDetailSplitQty(loginService.activeUser.token, tmp);

                            if (valData.isSuccess == false)
                            {
                                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Update Failed..!");
                            }
                        }
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Maximum allowed: [" + dataEdit.FirstOrDefault().QtyBase + "]. Cannot exceed the original quantity.");
                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Quantity must be greater than 0..!");
                }


            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            await LoadData();

            isLoading = false;
            StateHasChanged();
        }

    }
}

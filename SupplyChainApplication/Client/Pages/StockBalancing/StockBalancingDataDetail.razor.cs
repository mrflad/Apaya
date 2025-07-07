using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Services.StockBalancing;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Monitoring;
using SupplyChainApplication.Shared.MainModel.StockBalancing;

namespace SupplyChainApplication.Client.Pages.StockBalancing
{
    public partial class StockBalancingDataDetail : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        IJSObjectReference _jsModule;
        StockBalancingV2HeaderStoreData FileResult = new StockBalancingV2HeaderStoreData();
        StockBalancingV2Header Header = new StockBalancingV2Header();
        List<StockBalancingV2HeaderStoreDetail> Detail = new();
        List<StockBalancingTRTracking> Tracking = new();
        private bool isLoading = false;

        int IdStatusHeader = 0;
        int HeaderId = 0;
        string ExternalNo = string.Empty;
        string FromSiteName = string.Empty;
        string ToSiteName = string.Empty;

        string Filter { get; set; } = string.Empty;
        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/KoliDetailInbond.razor.js");
            await LoadData();
            isLoading = false;
            StateHasChanged();
        }

        private async Task LoadData()
        {
            try
            {
                FileResult = new();
                Header = new();

                QueryModel<StockBalancingV2Header> tmpHeader = new QueryModel<StockBalancingV2Header>();
                tmpHeader.Data = new StockBalancingV2Header();
                tmpHeader.Data.StockBalancingHeaderId = Convert.ToInt32(Id);

                var dataHeader = await StockBalancing.StockBalancingV2GetHeaderById(loginService.activeUser.token, tmpHeader);
                if (dataHeader.Data != null)
                {
                    Header = dataHeader.Data;
                }

                QueryModel<StockBalancingV2HeaderStore> tmpData = new QueryModel<StockBalancingV2HeaderStore>();
                tmpData.Data = new StockBalancingV2HeaderStore();
                tmpData.Data.StockBalancingHeaderId = Convert.ToInt32(Id);

                var data = await StockBalancing.StockBalancingV2GetHeaderStoreData(loginService.activeUser.token, tmpData);
                if (data.Data != null)
                {
                    FileResult = data.Data;
                }

                StateHasChanged();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task Item(int valId)
        {
            try
            {
                Detail = FileResult.StockBalancingV2HeaderStoreDetail.Where(x => x.HeaderStoreId == valId).ToList();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void EditStatus(int tmpStatus, int IdHeader, string TmpExternalNo, string tmpFromSiteName, string tmpToSiteName)
        {
            IdStatusHeader = tmpStatus;
            HeaderId = IdHeader;
            ExternalNo = TmpExternalNo;
            FromSiteName = tmpFromSiteName;
            ToSiteName = tmpToSiteName;

        }

        private void ModalStatusClose()
        {
            IdStatusHeader = 0;
            HeaderId = 0;
            ExternalNo = string.Empty;
            FromSiteName = string.Empty;
            ToSiteName = string.Empty;
        }

        private async Task SaveSatatus()
        {
            try
            {
                QueryModel<List<StockBalancingV2HeaderStore>> tmpData = new ();
                tmpData.Data = new List<StockBalancingV2HeaderStore>();

                StockBalancingV2HeaderStore val = new();
                val.HeaderStoreId = HeaderId;
                val.Status = IdStatusHeader;
                tmpData.userEmail = loginService.activeUser.userName;
                tmpData.Data.Add(val);


                var data = await StockBalancing.StockBalancingV2UpdateHeaderStoreStatus(loginService.activeUser.token, tmpData);
                if (data.Data != null)
                {
                    await OnInitializedAsync();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task SentData()
        {
            isLoading = true;
            try
            {
                List<StockBalancingV2HeaderStore> valdata = FileResult.StockBalancingV2HeaderStore.Where(x => x.Status == 1).ToList();

                if (valdata.Count() != 0)
                {

                    QueryModel<StockBalancingV2HeaderStoreData> tmpData = new();
                    tmpData.Data = new StockBalancingV2HeaderStoreData();

                    tmpData.Data.StockBalancingV2HeaderStore = valdata;
                    tmpData.Data.StockBalancingV2HeaderStoreDetail = FileResult.StockBalancingV2HeaderStoreDetail;
                    tmpData.Data.StockBalancingV2Header = Header;


                    var data = await StockBalancing.StockBalancingSentBridgeTR(loginService.activeUser.token, tmpData);
                    if (data.Data != null)
                    {
                        await OnInitializedAsync();
                    }
                }
                else
                {
                    await OnInitializedAsync();
                }

                
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();

        }

        private async Task CancelAllData()
        {
            isLoading = true;
            try
            {

                List<StockBalancingV2HeaderStore> valdata = FileResult.StockBalancingV2HeaderStore.Where(x => x.Status == 1).ToList();

                if (valdata.Count() != 0)
                {
                    QueryModel<List<StockBalancingV2HeaderStore>> tmpData = new();
                    tmpData.Data = new List<StockBalancingV2HeaderStore>();

                    foreach (var valTmp in valdata)
                    {
                        StockBalancingV2HeaderStore val = new();
                        val.HeaderStoreId = valTmp.HeaderStoreId;
                        val.Status = 3;
                        tmpData.userEmail = loginService.activeUser.userName;
                        tmpData.Data.Add(val);
                    }
                 
                    var data = await StockBalancing.StockBalancingV2UpdateHeaderStoreStatus(loginService.activeUser.token, tmpData);
                    if (data.Data != null)
                    {
                        await OnInitializedAsync();
                    }
                }
                else
                {
                    await OnInitializedAsync();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();

        }

        public bool IsVisible(StockBalancingV2HeaderStore item)
        {
            if (string.IsNullOrEmpty(Filter))
                return true;

            string statusText = item.Status switch
            {
                1 => "New",
                2 => "Release",
                3 => "Cancel",
                _ => ""
            };


            if (item.FromSiteName.ToString().Contains(Filter, StringComparison.OrdinalIgnoreCase))
                return true;

            if (item.FromSiteName.ToString().StartsWith(Filter) || item.FromSiteName.ToString().StartsWith(Filter))
                return true;

            if (item.ToSiteName.ToString().Contains(Filter, StringComparison.OrdinalIgnoreCase))
                return true;

            if (item.ToSiteName.ToString().StartsWith(Filter) || item.ToSiteName.ToString().StartsWith(Filter))
                return true;

            if (item.ExternalDocumentNo.ToString().Contains(Filter, StringComparison.OrdinalIgnoreCase))
                return true;

            if (item.ExternalDocumentNo.ToString().StartsWith(Filter) || item.ExternalDocumentNo.ToString().StartsWith(Filter))
                return true;

            if (statusText.Contains(Filter, StringComparison.OrdinalIgnoreCase))
                return true;

            var relatedDetails = FileResult.StockBalancingV2HeaderStoreDetail.Where(d => d.HeaderStoreId == item.HeaderStoreId);
            foreach (var d in relatedDetails)
            {
                if (d.ItemNo.Contains(Filter, StringComparison.OrdinalIgnoreCase) ||
                    d.ItemName.Contains(Filter, StringComparison.OrdinalIgnoreCase)) 
                {
                    return true;
                }
            }

            return false;
        }

        private async Task CheckTracking(string DocumentNo)
        {
            isLoading = true;
            try
            {
                Tracking.Clear();
                QueryModel<StockBalancingTRTracking> tmpData = new();
                tmpData.Data = new StockBalancingTRTracking();
                tmpData.Data.DocumentNo = DocumentNo;

                var data = await StockBalancing.StockBalancingGetV2TRTracking(loginService.activeUser.token, tmpData);
                if (data.Data != null)
                {
                    Tracking = data.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();

        }


        private void SentAsync()
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;

            StateHasChanged();
        }

        private void CancelAsync()
        {
            isConfirmButtonClicked = false;
            isModalVisible = true;

            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {

            if (choice == true && isConfirmButtonClicked == true)
            {
                await SentData(); //Confirm
            }

            if (choice == true && isConfirmButtonClicked == false)
            {
                 await CancelAllData(); //Cancel
            }

            isModalVisible = false;

            StateHasChanged();

        }


    }



}

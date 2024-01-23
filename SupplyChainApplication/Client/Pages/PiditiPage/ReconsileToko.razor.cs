using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using System.Linq;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ReconsileToko : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public string ToSiteId { get; set; }

        [Parameter]
        public string WaveNumbers { get; set; }

        [Parameter]
        public string Initial { get; set; }

        private bool isLoading = true;
        public List<ReconciledTokoHeader> ReconciledTokoHeaders { get; set; }
        public string SearchTerms { get; set; } = "";
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalItems => FilteredData.Count();
        private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        public bool IsDetailPopupVisible { get; set; } = false;
        public List<DataByInitialAndItemNo> DetailData { get; set; } = new List<DataByInitialAndItemNo>();
        private List<ReconciledTokoHeader> selectedItems = new List<ReconciledTokoHeader>();
        private bool showMessageModal = false;
        private string message = "";
        private bool isDataNotFoundVisible = false;
        private string SelectedNoKoli { get; set; }
        public List<DataNoKoli> DataNoKoliItems { get; set; } = new List<DataNoKoli>();


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            var result = await PiditiService.GetReconciledTokoHeader(ToSiteId, WaveNumbers);
            if (result.isSuccess)
            {
                ReconciledTokoHeaders = result.Data;
            }
            var noKoliResult = await PiditiService.GetDataNoKoli(WaveNumbers);
            if (noKoliResult.isSuccess)
            {
                DataNoKoliItems = noKoliResult.Data;
            }
            isLoading = false;
        }

        private void NextPage() => currentPage = currentPage < totalPages ? currentPage + 1 : currentPage;
        private void PrevPage() => currentPage = currentPage > 1 ? currentPage - 1 : currentPage;
        private bool CanNext => currentPage < totalPages;
        private bool CanPrev => currentPage > 1;

        private string GetRowStyle(ReconciledTokoHeader item)
        {
            if (item.Diferent < 0) return "background-color: #ffeb3b;";
            if (item.StatusName == "Cancel DC")
            {
                return "background-color: #964B00; color: white;";
            }
            else if (item.AdjustedQtyPicklist == 0 || item.Diferent < 0)
            {
                return "background-color: #ff0000; color: white;";
            }

            if (item.Diferent == 0) return "background-color: transparent; color: black;";
            return "background-color: transparent;";
        }

        private void HandleCheckboxChange(ReconciledTokoHeader item)
        {
            if (selectedItems.Contains(item)) selectedItems.Remove(item);
            else selectedItems.Add(item);
            StateHasChanged();
        }

       

        public async Task<bool> ViewDetail(decimal itemNo, string initials)
        {
            var result = await PiditiService.GetDataByInitialAndItemNo(itemNo, initials);
            if (result.isSuccess && result.Data != null && result.Data.Any())
            {
                DetailData.AddRange(result.Data);
                return true;
            }
            return false;
        }



       
        private IEnumerable<ReconciledTokoHeader> FilteredData => ReconciledTokoHeaders?
   .Where(item =>
       item.WaveNumber?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.ItemNo?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.Description?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.InternalShipmentNumber?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.Lottable2?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.UOM?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true);

        private IEnumerable<ReconciledTokoHeader> PagedFilteredData => FilteredData
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize);


       

        public bool AllItemsAdjustedQtyPicklistZero()
        {
            if (ReconciledTokoHeaders == null) return false;
            return ReconciledTokoHeaders.All(item => item.AdjustedQtyPicklist == 0) && !ReconciledTokoHeaders.Any(item => item.AdjustedQtyPicklist < 0);
        }

        public async Task UpdateSingleDetailData(DataByInitialAndItemNo detailData)
        {
            var updateModel = new UpdateRejectDetailDataTokoStatus
            {
                IdDetailDataToko = (int)detailData.IdDetailDataToko,
                Initial = detailData.Initial.ToString(),
                ItemNo = detailData.ItemNo.ToString(),
            };

            var queryModel = new QueryModel<UpdateRejectDetailDataTokoStatus> { Data = updateModel };
            var result = await PiditiService.UpdateRejectDetailDataTokoStatus(queryModel);

            if (result.isSuccess)
            {
                IsDetailPopupVisible = false;
                message = "Data successfully updated.";
                showMessageModal = true;
                await OnInitializedAsync();

            }
            else
            {
                IsDetailPopupVisible = false;
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }
        }
        public async Task ViewSelectedDetails()
        {
            isLoading = true;
            DetailData.Clear();
            bool isDataFound = false;
            foreach (var item in selectedItems)
            {
                string waveNumberDecimal = item.Initial.ToString();

                var dataFound = await ViewDetail(decimal.Parse(item.ItemNo), waveNumberDecimal);
                if (dataFound)
                {
                    isDataFound = true;
                }
            }

            if (isDataFound)
            {
                IsDetailPopupVisible = true;
            }
            else
            {
                isDataNotFoundVisible = true;
            }
            isLoading = false;
        }

        private async Task GetDataByWaveNumber()
        {
            var result = await PiditiService.GetDataByWaveNumber(Initial);
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "ReconciledDC.pdf", "application/pdf", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }

        private bool showModal = false;

        private void ToggleModal()
        {
            showModal = !showModal;
        }

        //private void OnChangeNoKoli(ChangeEventArgs e)
        //{
        //    SelectedNoKoli = e.Value.ToString();
        //}

       private void Sitenya(ChangeEventArgs e)
    {
        SelectedNoKoli = e.Value.ToString();
        StateHasChanged();
    }

    private async Task ConfirmSelection(string SelectedNoKolis)
    {
        isLoading = true;
            SelectedNoKolis = SelectedNoKoli;

        var result = await PiditiService.GetDataByWaveNumbertoko(WaveNumbers, SelectedNoKolis);
        if (result.isSuccess && result.Data != null)
        {
            // Handle the response
            await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "DataByWaveNumbertoko.pdf", "application/pdf", result.Data);
        }
        else
        {
            Console.WriteLine("Error: " + result.ErrorMessage);
        }
        isLoading = false;
        ToggleModal(); // Close modal after completion
    }

       


    }
}

using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using DocumentFormat.OpenXml.Wordprocessing;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class SummaryPicklistToko : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public List<GetHeaderPicklistToko> FileResult { get; set; }

        private bool showMessageModal = false;

        private bool isRejectPopupVisible = false;

        public IEnumerable<IGrouping<string, GetHeaderPicklistToko>> groupedFileResults;
        private bool isLoading = true;
        public string SearchTerm { get; set; } = "";

        private List<int> selectedIds = new List<int>();

        private GetHeaderPicklistToko currentItemForApproved;

        private string message = "";

        private bool isApprovedPopupVisible = false;
        private string reasonnya;

        private List<HistoryInitialWithStatus> historyData;
        private bool isHistoryPopupVisible = false;
        public string token;
        private int currentPage = 1;
        private int pageSize = 10;
        private int _totalItems;
        private int _totalPages;

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = true;
            var result = await PiditiService.GetHeaderPicklistToko("0", loginService.activeUser.location, token);
            if (result.isSuccess)
            {
                FileResult = result.Data;
                UpdateGroupedFileResults();
            }
            isLoading = false;
        }

        private void NextPage()
        {
            if (CanNext)
            {
                currentPage++;
                UpdateGroupedFileResults();
            }
        }

        private void PrevPage()
        {
            if (CanPrev)
            {
                currentPage--;
                UpdateGroupedFileResults();
            }
        }

        private bool CanNext => currentPage < totalPages;
        private bool CanPrev => currentPage > 1;

        public int totalItems
        {
            get => _totalItems;
            private set => _totalItems = value;
        }

        public int totalPages
        {
            get => _totalPages;
            private set => _totalPages = value;
        }

        private void UpdateGroupedFileResults()
        {
            var filteredData = FileResult
                .Where(item => item.IdStatus != 1 &&
                               (item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                                item.WaveNumber.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                item.ToSiteName?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true));

            // Sort by descending order to get newest data first
            var sortedData = filteredData.OrderByDescending(x => x.IdHeaderPicklist);

            // Paginate the sorted data
            var paginatedData = sortedData
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .GroupBy(x => x.Initial)
                .OrderByDescending(group => group.Max(x => x.IdHeaderPicklist)); // Keep the sorting consistent within groups

            groupedFileResults = paginatedData;

            // Update totalItems after filtering to ensure correct pagination calculation
            totalItems = filteredData.Count();
            totalPages = (int)Math.Ceiling((decimal)totalItems / pageSize);
        }

        public void NavigateToReconsileDC(string initial)
        {
            string tempurl = Base64Encode(loginService.activeUser.location.ToString() + ";" + initial);
            NavigationManager.NavigateTo($"/ReconsileToko/{tempurl}");
        }
        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        private bool IsAnySelectedBalanced => FileResult.Any(x => selectedIds.Contains(x.IdHeaderPicklist) && x.IsBalanced);
        private void ConfirmSelected()
        {
            var selectedItem = FileResult.FirstOrDefault(x => selectedIds.Contains(x.IdHeaderPicklist) && x.IsBalanced);
            if (selectedItem != null)
            {
                OpenApprovedPopup(selectedItem);
            }
        }

        private void SelectRow(GetHeaderPicklistToko item)
        {
            if (item != null)
            {
                if (selectedIds.Contains(item.IdHeaderPicklist))
                    selectedIds.Remove(item.IdHeaderPicklist);
                else
                    selectedIds.Add(item.IdHeaderPicklist);

                StateHasChanged();
            }
        }

        private void OpenApprovedPopup(GetHeaderPicklistToko item)
        {
            currentItemForApproved = item;
            isApprovedPopupVisible = true; // Assuming isRejectPopupVisible is a boolean field controlling the visibility of the popup
        }

        public async Task SaveEditApproved()
        {
            if (string.IsNullOrWhiteSpace(reasonnya))
            {
                await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
                return;
            }
            var updateModel = new AllApprovedModelcs
            {

                

                Initial = currentItemForApproved.Initial
            };

            QueryModel<AllApprovedModelcs> acong = new QueryModel<AllApprovedModelcs>();
            acong = new QueryModel<AllApprovedModelcs>();
            acong.Data = new AllApprovedModelcs();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var queryModel = acong;
            var result = await PiditiService.UpdateApprovedStatusToko(token, queryModel);

            if (result.isSuccess)
            {
                isApprovedPopupVisible = false;
                message = "Data successfully updated.";
                showMessageModal = true;
                await OnInitializedAsync();
            }
            else
            {
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }
        }

        private async Task FetchHistory(string initial)
        {
            var result = await PiditiService.GetHistoryInitialWithStatus(token, initial);
            if (result.isSuccess && result.Data != null)
            {

                historyData = result.Data;
                isHistoryPopupVisible = true;
            }
            else
            {


            }
        }
    }
}

using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using System.IO;
using System.Linq;
using SupplyChainApplication.Shared.DbModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class HeaderPicklist : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public List<GetHeaderPicklist> FileResult { get; set; }
        private bool isLoading = false;

        public IEnumerable<IGrouping<string, GetHeaderPicklist>> groupedFileResults;
        public string SearchTerm { get; set; } = "";
        public List<GetHeaderPicklist> GetHeaderPicklists { get; set; }
        private int currentPage = 1;
        private int pageSize = 10;
        private GetHeaderPicklist currentItemForReject;

        private GetHeaderPicklist currentItemForApproved;
        private bool isRejectPopupVisible = false;

        private bool isApprovedPopupVisible = false;
        private string reasonnya;
        private bool showMessageModal = false;
        private string message = "";
        private List<int> selectedIds = new List<int>();

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            var result = await PiditiService.GetHeaderPicklist(10062);
            if (result.isSuccess)
            {
                FileResult = result.Data;
                GetHeaderPicklists = FileResult;
                UpdateGroupedFileResults();
            }
            isLoading = false;
        }

        private void OnSearchTermChanged(string newTerm)
        {
            SearchTerm = newTerm;
            UpdateGroupedFileResults();
        }

        private void OnPageChanged(int newPage)
        {
            currentPage = newPage;
            UpdateGroupedFileResults();
        }

        private void OnPageSizeChanged(int newSize)
        {
            pageSize = newSize;
            UpdateGroupedFileResults();
        }

        public void NavigateToReconsileDC(string initial)
        {
            NavigationManager.NavigateTo($"/ReconsileDC/10062/{initial}");
        }

        private async Task DownloadInitialQRCode(int idHeaderPicklist)
        {
            isLoading = true;
            var result = await PiditiService.GetInitialByIdHeaderPicklist(idHeaderPicklist);
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", $"QRCode-{idHeaderPicklist}.pdf", "application/pdf", stream.ToArray());
                }
            }
            isLoading = false;
        }

        private void UpdateGroupedFileResults()
        {
            groupedFileResults = GetHeaderPicklists
                .Where(item => item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true && item.IdStatus == 1)
                .GroupBy(x => x.Initial);
        }


        private void SelectRow(GetHeaderPicklist item)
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

        private void OpenRejectPopupForSelected()
        {
            if (selectedIds.Any())
            {
                var firstSelectedItem = FileResult.FirstOrDefault(x => selectedIds.Contains(x.IdHeaderPicklist));
                OpenRejectPopup(firstSelectedItem);
            }
        }

        private void OpenRejectPopup(GetHeaderPicklist item)
        {
            currentItemForReject = item;
            isRejectPopupVisible = true;
        }

        public async Task SaveEdit()
        {
            if (string.IsNullOrWhiteSpace(reasonnya))
            {
                await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
                return;
            }
            var updateModel = new AllUpdateModelcs
            {
                IdHeaderPicklist = currentItemForReject.IdHeaderPicklist,
                Reasonnya = reasonnya,
                AuditUsername = "tegar.wirawan@mitra10.com"
            };

            var queryModel = new QueryModel<AllUpdateModelcs> { Data = updateModel };
            var result = await PiditiService.UpdatePicklistStatus(queryModel);

            if (result.isSuccess)
            {
                isRejectPopupVisible = false;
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

        private bool IsAnySelectedBalanced => FileResult.Any(x => selectedIds.Contains(x.IdHeaderPicklist) && x.IsBalanced);
        private void ConfirmSelected()
        {
            var selectedItem = FileResult.FirstOrDefault(x => selectedIds.Contains(x.IdHeaderPicklist) && x.IsBalanced);
            if (selectedItem != null)
            {
                OpenApprovedPopup(selectedItem);
            }
        }

        private void OpenApprovedPopup(GetHeaderPicklist item)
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
                IdHeaderPicklist = currentItemForApproved.IdHeaderPicklist,
                Reasonnya = reasonnya,
                AuditUsername = "tegar.wirawan@mitra10.com"
            };

            var queryModel = new QueryModel<AllApprovedModelcs> { Data = updateModel };
            var result = await PiditiService.UpdateApprovedStatus(queryModel);

            if (result.isSuccess)
            {
                isRejectPopupVisible = false;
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

    }
}

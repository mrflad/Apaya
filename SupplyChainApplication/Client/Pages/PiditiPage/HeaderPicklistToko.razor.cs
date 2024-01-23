using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class HeaderPicklistToko : ComponentBase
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

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            var result = await PiditiService.GetHeaderPicklistToko(10007);
            if (result.isSuccess)
            {
                FileResult = result.Data;
                UpdateGroupedFileResults();
            }
            isLoading = false;
        }

        private void UpdateGroupedFileResults()
        {
            groupedFileResults = FileResult
                .Where(item => item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true && item.IdStatus == 2)
                .GroupBy(x => x.Initial);
        }

        public void NavigateToReconsileDC(string initial)
        {
            NavigationManager.NavigateTo($"/ReconsileToko/10007/{initial}");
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

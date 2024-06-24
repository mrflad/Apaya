using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class HeaderTrackingUser : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public List<GetHeaderTrackingUser> FileResult { get; set; }

        private bool showMessageModal = false;

        private bool isRejectPopupVisible = false;

        public IEnumerable<IGrouping<string, GetHeaderTrackingUser>> groupedFileResults;
        private bool isLoading = true;
        public string SearchTerm { get; set; } = "";

        private List<int> selectedIds = new List<int>();

      

        private string message = "";

      
        
        public string token;
        private List<GetHeaderTrackingUser> selectedItems = new List<GetHeaderTrackingUser>();
        private int currentPage = 1;
        private int pageSize = 10;
        private int _totalItems;
        private int _totalPages;
        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = true;
         
            var result = await PiditiService.TrackingUser(token, loginService.activeUser.location);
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
                .Where(item => 
                               (item.store?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                                item.externalDocumentNo.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)));

            // Sort by descending order to get newest data first
            var sortedData = filteredData.OrderByDescending(x => x.IdHeaderTrackingUser);

            // Paginate the sorted data
            var paginatedData = sortedData
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .GroupBy(x => x.externalDocumentNo)
                .OrderByDescending(group => group.Max(x => x.IdHeaderTrackingUser)); // Keep the sorting consistent within groups

            groupedFileResults = paginatedData;

            // Update totalItems after filtering to ensure correct pagination calculation
            totalItems = filteredData.Count();
            totalPages = (int)Math.Ceiling((decimal)totalItems / pageSize);
        }



        public void NavigateToReconsileDC(string NoBA)
        {
            string tempurl = Base64Encode(loginService.activeUser.location.ToString() + ";" + NoBA);
            NavigationManager.NavigateTo($"/DetailTrackingUser/{tempurl}");
        }
        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }




       


       
       

       
    }
}

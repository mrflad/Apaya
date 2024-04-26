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

        private string iDStatus = "2";

        private bool isApprovedPopupVisible = false;
        private string reasonnya;

        private List<HistoryInitialWithStatus> historyData;
        private bool isHistoryPopupVisible = false;
        public string token;

        public List<GetHeaderPicklistToko> GetHeaderPicklistsToko { get; set; }


        private List<GetHeaderPicklistToko> selectedItems = new List<GetHeaderPicklistToko>();
        private int currentPage = 1;
        private int pageSize = 10;
        private int _totalItems;
        private int _totalPages;
        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = true;

            var updateModel = new GetHeaderPicklistTokoModel
            {

               IdStatus = "2"
            };

            QueryModel<GetHeaderPicklistTokoModel> acong = new QueryModel<GetHeaderPicklistTokoModel>();
            acong = new QueryModel<GetHeaderPicklistTokoModel>();
            acong.Data = new GetHeaderPicklistTokoModel();
            acong.Data = updateModel;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetHeaderPicklistToko(acong, token);

            if (result.isSuccess)
            {
                FileResult = result.Data;
                GetHeaderPicklistsToko = FileResult;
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
            if (FileResult != null)
            {
                var filteredData = FileResult
                    .Where(item => item.IdStatus == 2 &&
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
            else
            {
                // Set totalItems to 0 if FileResult is null
                totalItems = 0;
                totalPages = 0;
                groupedFileResults = null;
            }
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

        
       

        private void SelectRow(GetHeaderPicklistToko item)
        {
            selectedIds.Clear(); // Kosongkan list
            if (item != null)
            {
                selectedIds.Add(item.IdHeaderPicklist); // Tambahkan item baru ke list
            }
        }


        private void OpenApprovedPopup(GetHeaderPicklistToko item)
        {
            currentItemForApproved = item;
            isApprovedPopupVisible = true; // Assuming isRejectPopupVisible is a boolean field controlling the visibility of the popup
        }

        public async Task SaveEditApproved()
        {
           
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
            var HistoryInitialnya = new KoliDataModel
            {


                Initial = initial
            };

            QueryModel<KoliDataModel> acong = new QueryModel<KoliDataModel>();
            acong = new QueryModel<KoliDataModel>();
            acong.Data = new KoliDataModel();
            acong.Data = HistoryInitialnya;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);



            var result = await PiditiService.GetHistoryInitialWithStatus(acong, token);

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

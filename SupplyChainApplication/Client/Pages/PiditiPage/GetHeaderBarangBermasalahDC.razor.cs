using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using System.Linq;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class GetHeaderBarangBermasalahDC : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public List<GetHeaderBarangBermasalah> FileResult { get; set; }


        private bool showMessageModal = false;

        private bool isRejectPopupVisible = false;

        public IEnumerable<IGrouping<string, GetHeaderBarangBermasalah>> groupedFileResults;
        private bool isLoading = true;
        public string SearchTerm { get; set; } = "";

        private List<int> selectedIds = new List<int>();

        private GetHeaderBarangBermasalah currentItemForApproved;

        private string message = "";

        private string iDStatus = "4";

        private bool isApprovedPopupVisible = false;
        private string reasonnya;

        private List<HistoryInitialWithStatus> historyData;
        private bool isHistoryPopupVisible = false;
        public string token;
        private List<GetHeaderBarangBermasalah> selectedItems = new List<GetHeaderBarangBermasalah>();
        private int currentPage = 1;
        private int pageSize = 10;
        private int _totalItems;
        private int _totalPages;

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");

            isLoading = true;
            string tempurl = Base64Encode(iDStatus);
            var result = await PiditiService.GetHeaderBarangBermasalahDC(iDStatus, loginService.activeUser.location, token);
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
                .Where(item => item.IdStatus == 4 &&
                               (item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                                item.WaveNumber.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                item.ToSiteName?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true));

            var sortedData = filteredData.OrderByDescending(x => x.IdHeaderPicklist);

            var paginatedData = sortedData
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .GroupBy(x => x.Initial)
                .OrderByDescending(group => group.Max(x => x.IdHeaderPicklist));

            groupedFileResults = paginatedData;

            totalItems = filteredData.Count();
            totalPages = (int)Math.Ceiling((decimal)totalItems / pageSize);
        }

        public async Task NavigateToDetailBarsak(string initial, string nomorBA, string toSiteId)
        {
            string tempurl = Base64Encode($"{loginService.activeUser.location};{initial};{nomorBA};{toSiteId}");
          
            NavigationManager.NavigateTo($"/DetailSuggestBADC/{tempurl}");

            var updateModel = new AllApprovedModelcs
            {
                Initial = initial
            };

            QueryModel<AllApprovedModelcs> acong = new QueryModel<AllApprovedModelcs>
            {
                Data = updateModel,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var queryModel = acong;
            var results = await PiditiService.UpdateReadBarangRusakDC(token, queryModel);

            if (results.isSuccess)
            {
                message = "Data successfully updated.";
            }
            else
            {
                message = "Error occurred: " + results.ErrorMessage;
            }
        }



        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        private bool IsAnySelectedBalanced => FileResult.Any(x => selectedIds.Contains(x.IdHeaderPicklist));

        private string GetRowStyle(IGrouping<string, GetHeaderBarangBermasalah> group)
        {
            var item = group.FirstOrDefault(); // Mengambil item pertama dari grup

            if (item == null)
            {
                return "background-color: transparent;";
            }

            if (item.IdStatusRead == 0)
            {
                return "background-color: #B0E0E6";
            }
            else if (item.IdStatusRead != 0)
            {
                return "background-color: transparent; color: black;";
            }

            return "background-color: transparent;";
        }
    }
}

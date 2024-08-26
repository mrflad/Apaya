using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class SummaryHeaderBarangBermasalah : ComponentBase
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

        private string iDStatus = "0";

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

        public DateTime StartDate { get; set; } = DateTime.Today.AddMonths(-1);
        public DateTime EndDate { get; set; } = DateTime.Today;
        public string NomorBa { get; set; }
        public string IdStatusnya = "2";


        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = true;
            string tempurl = Base64Encode(iDStatus);



            var updateModel = new GetHeaderBarangBermasalahTokoModel
            {
               
                IdStatus = iDStatus
               
            };

            QueryModel<GetHeaderBarangBermasalahTokoModel> acongbarsaktokonya = new QueryModel<GetHeaderBarangBermasalahTokoModel>
            {
                Data = updateModel,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.GetHeaderBarangBermasalah(acongbarsaktokonya, token);

           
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
                .Where(item => (item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                                item.WaveNumber.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                item.ToSiteName?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true));

            // Sort by descending order to get newest data first
            var sortedData = filteredData.OrderByDescending(x => x.IdHeaderPicklist);

            // Paginate the sorted data
            var paginatedData = sortedData
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .GroupBy(x => x.NomorBA)
                .OrderByDescending(group => group.Max(x => x.IdHeaderPicklist)); // Keep the sorting consistent within groups

            groupedFileResults = paginatedData;

            // Update totalItems after filtering to ensure correct pagination calculation
            totalItems = filteredData.Count();
            totalPages = (int)Math.Ceiling((decimal)totalItems / pageSize);
        }



        public void NavigateToDetailBarsak(string initial, string nomorBA)
        {
         

            string tempurl = Base64Encode($"{loginService.activeUser.location};{initial};{nomorBA};");
            NavigationManager.NavigateTo($"/DetailSuggestBA/{tempurl}");
        }
        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        private bool IsAnySelectedBalanced => FileResult.Any(x => selectedIds.Contains(x.IdHeaderPicklist));


        public async Task ProcessData()
        {
            var updateModel = new BAReportParam
            {
                ToSiteId = loginService.activeUser?.location ?? string.Empty,
                IdStatus = IdStatusnya,
                Initial = NomorBa ?? string.Empty,
                StartDate = StartDate.ToString("yyy-MM-dd"),
                EndDate = EndDate.ToString("yyy-MM-dd")
            };

            QueryModel<BAReportParam> acong = new QueryModel<BAReportParam>();
            acong = new QueryModel<BAReportParam>();
            acong.Data = new BAReportParam();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);

            var queryModel = acong;
            var result = await PiditiService.GetHeaderSuggestBarsakTokoReport(token, queryModel);

            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "Barang Bermasalah "+"("+StartDate.ToString("dd-MM-yyy")+" - "+EndDate.ToString("dd-MM-yyy")+")"+ ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }







    }
}

using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Linq;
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

        public List<GetHeaderPicklistToko> FileResult { get; set; } = new List<GetHeaderPicklistToko>();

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

        private List<HistoryInitialWithStatus> historyData = new List<HistoryInitialWithStatus>();
        private bool isHistoryPopupVisible = false;
        public string token;

        public List<GetHeaderPicklistToko> GetHeaderPicklistsToko { get; set; }

        private List<GetHeaderPicklistToko> selectedItems = new List<GetHeaderPicklistToko>();

        private GetTotalPagesForPicklistToko totalnyass = new GetTotalPagesForPicklistToko { TotalPages = 1 };

        private int currentPage = 1;
        private int pageSize = 10;
        private int totalPages;

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = true;

            var updateModel = new GetHeaderPicklistTokoModel
            {
                IdStatus = iDStatus,
                currentPage = currentPage.ToString(),
                pageSize = pageSize.ToString()
            };

            QueryModel<GetHeaderPicklistTokoModel> acong = new QueryModel<GetHeaderPicklistTokoModel>
            {
                Data = updateModel,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.GetHeaderPicklistToko(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                FileResult = result.Data;
                GetHeaderPicklistsToko = FileResult;
                UpdateGroupedFileResults();
            }
            else
            {
                FileResult = new List<GetHeaderPicklistToko>(); // Set to empty list if failed or null
                groupedFileResults = Enumerable.Empty<IGrouping<string, GetHeaderPicklistToko>>(); // Initialize as empty collection
            }

            if (FileResult != null && FileResult.Any())
            {


                var updateModelSearch = new GetHeaderPicklistTokoModel
                {
                    IdStatus = iDStatus,
                    currentPage = currentPage.ToString(),
                    pageSize = pageSize.ToString()
                };

                QueryModel<GetHeaderPicklistTokoModel> acongSearch = new QueryModel<GetHeaderPicklistTokoModel>
                {
                    Data = updateModelSearch,
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var totalPagesResult = await PiditiService.GetTotalPagesForPicklistToko(acongSearch, token);

                if (totalPagesResult.isSuccess && totalPagesResult.Data != null && totalPagesResult.Data.Any())
                {
                    totalnyass = totalPagesResult.Data.First(); // Ambil total halaman dari server jika tersedia
                }
                else
                {
                    totalnyass = new GetTotalPagesForPicklistToko { TotalPages = totalPages }; // Gunakan perhitungan lokal jika gagal
                }
            }

            isLoading = false;
        }



        private async Task GoToPreviousPage()
        {
            if (currentPage > 1)
            {
                currentPage--;
                await OnInitializedAsync();  // Muat data untuk halaman yang baru
            }
        }

        private async Task GoToNextPage()
        {
            if (currentPage < totalnyass.TotalPages)
            {
                currentPage++;
                await OnInitializedAsync();
            }
        }

        private void UpdateGroupedFileResults()
        {
            if (FileResult != null && FileResult.Any())
            {
                groupedFileResults = FileResult
                    .GroupBy(x => x.Initial)
                    .OrderByDescending(group => group.Max(x => x.AuditDateTime));
            }
            else
            {
                groupedFileResults = Enumerable.Empty<IGrouping<string, GetHeaderPicklistToko>>();
            }
        }



        private async Task HandleSearchInputAsync(ChangeEventArgs e)
        {
            SearchTerm = e.Value?.ToString();
            currentPage = 1; // Reset currentPage ke 1 setiap kali pencarian

            if (string.IsNullOrWhiteSpace(SearchTerm))
            {
                await OnInitializedAsync();
            }
            else
            {
                await UpdateGroupedFileResultsForSearch();
            }

            StateHasChanged();
        }





        private async Task UpdateGroupedFileResultsForSearch()
        {

            var updateModeltoko = new GetHeaderPicklistTokoModelSearch
            {

                IdStatus = iDStatus,
                currentPage = currentPage.ToString(),
                initial = SearchTerm,
                pageSize = pageSize.ToString()
            };

            QueryModel<GetHeaderPicklistTokoModelSearch> acongsearchtoko = new QueryModel<GetHeaderPicklistTokoModelSearch>();
            acongsearchtoko = new QueryModel<GetHeaderPicklistTokoModelSearch>();
            acongsearchtoko.Data = new GetHeaderPicklistTokoModelSearch();
            acongsearchtoko.Data = updateModeltoko;
            acongsearchtoko.locationid = Convert.ToInt32(loginService.activeUser.location);

            // Lakukan pencarian berdasarkan model
            var totalPagesResult = await PiditiService.GetTotalPagesForPicklistTokoSearch(acongsearchtoko, token);

            // Ambil total halaman untuk pencarian
     

            if (totalPagesResult.isSuccess && totalPagesResult.Data != null && totalPagesResult.Data.Any())
            {
                var totalPagesFromServer = totalPagesResult.Data.First(); // Ambil total halaman dari server jika tersedia
                totalnyass = totalPagesFromServer; // Update totalnyass dengan data dari server
                totalPages = totalnyass.TotalPages; // Sesuaikan penggunaan properti dari objek yang diambil
            }
            else
            {
                totalnyass = new GetTotalPagesForPicklistToko { TotalPages = 1 }; // Gunakan perhitungan lokal jika gagal
                totalPages = totalnyass.TotalPages;
            }

            // Buat model untuk pencarian
            var searchModel = new QueryModel<GetHeaderPicklistTokoModel>
            {
                Data = new GetHeaderPicklistTokoModel
                {
                    IdStatus = iDStatus,
                    currentPage = currentPage.ToString(),
                    pageSize = pageSize.ToString()
                },
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

              var updateModel = new GetHeaderPicklistTokoModelSearch
              {
                IdStatus = iDStatus,
                currentPage = currentPage.ToString(),
                initial = SearchTerm,
                pageSize = pageSize.ToString()
            };

            QueryModel<GetHeaderPicklistTokoModelSearch> acong = new QueryModel<GetHeaderPicklistTokoModelSearch>();
            acong = new QueryModel<GetHeaderPicklistTokoModelSearch>();
            acong.Data = new GetHeaderPicklistTokoModelSearch();
            acong.Data = updateModel;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);

            // Lakukan pencarian berdasarkan model
            var result = await PiditiService.GetHeaderPicklistTokoSearch(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                FileResult = result.Data
                    .Where(item => item.IdStatus == "2" &&
                                   (item.Initial?.Contains(SearchTerm) == true ||
                                    item.WaveNumber.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                    item.ToSiteName?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true))
                    .ToList();
            }
            else
            {
                FileResult = new List<GetHeaderPicklistToko>(); // Set ke list kosong jika pencarian gagal
            }

            var pagedData = FileResult
                .GroupBy(x => x.Initial)
                .OrderByDescending(group => group.Max(x => x.IdHeaderPicklist));

            groupedFileResults = pagedData;
        }





        public void NavigateToReconsileDC(string initial, string IdStatus)
        {
           


            string tempUrl = Base64Encode($"{loginService.activeUser.location};{initial};{IdStatus}");
            NavigationManager.NavigateTo($"/ReconsileToko/{tempUrl}");
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        private void SelectRow(GetHeaderPicklistToko item)
        {
            selectedIds.Clear();
            if (item != null)
            {
                selectedIds.Add(item.IdHeaderPicklist);
            }
        }

        private void OpenApprovedPopup(GetHeaderPicklistToko item)
        {
            currentItemForApproved = item;
            isApprovedPopupVisible = true;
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
                // Handle the case where fetching history fails
            }
        }
    }
}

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
    public partial class GetHeaderBarangBermasalahDC : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public List<GetHeaderBarangBermasalah> FileResult { get; set; } = new List<GetHeaderBarangBermasalah>();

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

        private List<HistoryInitialWithStatus> historyData = new List<HistoryInitialWithStatus>();
        private bool isHistoryPopupVisible = false;
        public string token;

        public List<GetHeaderBarangBermasalah> GetHeaderPicklistsToko { get; set; }

        private List<GetHeaderBarangBermasalah> selectedItems = new List<GetHeaderBarangBermasalah>();

        private GetTotalPagesForPicklistToko totalnyass = new GetTotalPagesForPicklistToko { TotalPages = 1 };

        private int currentPage = 1;
        private int pageSize = 10;
        private int totalPages;

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = true;

            var updateModel = new GetHeaderBarangBermasalahDCModel
            {
                DepartureSite = loginService.activeUser.location,
                IdStatus = iDStatus,
                currentPage = currentPage.ToString(),
                pageSize = pageSize.ToString()
            };

            QueryModel<GetHeaderBarangBermasalahDCModel> acong = new QueryModel<GetHeaderBarangBermasalahDCModel>
            {
                Data = updateModel,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.GetHeaderBarangBermasalahDC(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                FileResult = result.Data;
                GetHeaderPicklistsToko = FileResult;
                UpdateGroupedFileResults();
            }
            else
            {
                FileResult = new List<GetHeaderBarangBermasalah>(); // Set to empty list if failed or null
                groupedFileResults = Enumerable.Empty<IGrouping<string, GetHeaderBarangBermasalah>>(); // Initialize as empty collection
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

                var totalPagesResult = await PiditiService.GetTotalPagesForSuggestBarangRusakDC(acongSearch, token);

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
                groupedFileResults = Enumerable.Empty<IGrouping<string, GetHeaderBarangBermasalah>>();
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
            // Ambil total halaman untuk pencarian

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
            var searchModel = new QueryModel<GetHeaderBarangBermasalahDCModel>
            {
                Data = new GetHeaderBarangBermasalahDCModel
                {
                    DepartureSite = loginService.activeUser.location,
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
            var result = await PiditiService.GetHeaderSuggestBarangRusakDCSearch(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                FileResult = result.Data
                    .Where(item => item.IdStatus == "4" &&
                                   (item.Initial?.Contains(SearchTerm) == true ||
                                    item.WaveNumber.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                    item.ToSiteName?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true))
                    .ToList();
            }
            else
            {
                FileResult = new List<GetHeaderBarangBermasalah>(); // Set ke list kosong jika pencarian gagal
            }

            var pagedData = FileResult
                .GroupBy(x => x.Initial)
                .OrderByDescending(group => group.Max(x => x.IdHeaderPicklist));

            groupedFileResults = pagedData;
        }



        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task NavigateToDetailBarsak(string initial, string nomorBA, string toSiteId, string idStatus)
        {
            string tempurl = Base64Encode($"{loginService.activeUser.location};{initial};{nomorBA};{toSiteId};{idStatus}");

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

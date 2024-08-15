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
    public partial class HeaderTrackingUserDC : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public List<GetHeaderTrackingUser> FileResult { get; set; } = new List<GetHeaderTrackingUser>();

        public IEnumerable<IGrouping<string, GetHeaderTrackingUser>> groupedFileResults;
        private bool isLoading = true;
        public string SearchTerm { get; set; } = "";
        private string iDStatus = "2";
        public string token;

        public List<GetHeaderTrackingUser> GetHeaderPicklistsToko { get; set; }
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

            var result = await PiditiService.GetHeaderTrackingUserDC(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                FileResult = result.Data;
                GetHeaderPicklistsToko = FileResult;
                UpdateGroupedFileResults();
            }
            else
            {
                FileResult = new List<GetHeaderTrackingUser>(); 
                groupedFileResults = Enumerable.Empty<IGrouping<string, GetHeaderTrackingUser>>(); 
            }

            if (FileResult != null && FileResult.Any())
            {
                var totalPagesResult = await PiditiService.GetTotalPagesForPicklistDC(loginService.activeUser.location, pageSize, token);
                if (totalPagesResult.isSuccess && totalPagesResult.Data != null && totalPagesResult.Data.Any())
                {
                    totalnyass = totalPagesResult.Data.First(); 
                }
                else
                {
                    totalnyass = new GetTotalPagesForPicklistToko { TotalPages = totalPages }; 
                }
            }

            isLoading = false;
        }

        private async Task GoToPreviousPage()
        {
            if (currentPage > 1)
            {
                currentPage--;
                await OnInitializedAsync(); 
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
                    .GroupBy(x => x.externalDocumentNo)
                    .OrderByDescending(group => group.Max(x => x.AuditDateTime));
            }
            else
            {
                groupedFileResults = Enumerable.Empty<IGrouping<string, GetHeaderTrackingUser>>();
            }
        }

        private async Task HandleSearchInputAsync(ChangeEventArgs e)
        {
            SearchTerm = e.Value?.ToString();
            currentPage = 1;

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
            
            var totalPagesResult = await PiditiService.GetTotalPagesForPicklistDCSearch(loginService.activeUser.location, pageSize, SearchTerm, token);

            if (totalPagesResult.isSuccess && totalPagesResult.Data != null && totalPagesResult.Data.Any())
            {
                var totalPagesFromServer = totalPagesResult.Data.First(); 
                totalnyass = totalPagesFromServer; 
                totalPages = totalnyass.TotalPages; 
            }
            else
            {
                totalnyass = new GetTotalPagesForPicklistToko { TotalPages = 1 }; 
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

           
            var result = await PiditiService.GetHeaderTrackingUserDCSearch(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                FileResult = result.Data
                    .Where(item => 
                                   item.externalDocumentNo?.Contains(SearchTerm) == true ||
                                    item.store.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            else
            {
                FileResult = new List<GetHeaderTrackingUser>();
            }

            var pagedData = FileResult
                .GroupBy(x => x.externalDocumentNo)
                .OrderByDescending(group => group.Max(x => x.IdHeaderTrackingUser));

            groupedFileResults = pagedData;
        }

        public void NavigateToReconsileDC(string NoBA)
        {
            string tempurl = Base64Encode(loginService.activeUser.location.ToString() + ";" + NoBA);
            NavigationManager.NavigateTo($"/GetDetailTrackingUserDC/{tempurl}");
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

       
       
       
    }
}
